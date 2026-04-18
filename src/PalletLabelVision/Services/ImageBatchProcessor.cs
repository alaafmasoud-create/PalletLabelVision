using OpenCvSharp;
using PalletLabelVision.Models;

namespace PalletLabelVision.Services;

public sealed class ImageBatchProcessor
{
    private readonly AppSettings _settings;
    private readonly LabelDetector _labelDetector;
    private readonly OcrPreprocessor _ocrPreprocessor;
    private readonly OcrEngineService _ocrEngine;
    private readonly ResultExporter _exporter;

    public ImageBatchProcessor(
        AppSettings settings,
        LabelDetector labelDetector,
        OcrPreprocessor ocrPreprocessor,
        OcrEngineService ocrEngine,
        ResultExporter exporter)
    {
        _settings = settings;
        _labelDetector = labelDetector;
        _ocrPreprocessor = ocrPreprocessor;
        _ocrEngine = ocrEngine;
        _exporter = exporter;
    }

    public ProcessingResult Process(string imagePath)
    {
        string fileName = Path.GetFileName(imagePath);
        string nameWithoutExt = Path.GetFileNameWithoutExtension(imagePath);
        string annotatedPath = _exporter.BuildAnnotatedPath(nameWithoutExt);
        string cropPath = _exporter.BuildCropPath(nameWithoutExt);
        string debugPath = _exporter.BuildDebugPath(nameWithoutExt);

        try
        {
            using Mat original = Cv2.ImRead(imagePath, ImreadModes.Color);
            if (original.Empty())
            {
                return Fail(fileName, "Could not read image.");
            }

            LabelDetectionResult detection = _labelDetector.Detect(
                original,
                _settings.SaveDebugImages ? debugPath : null);

            if (!detection.Success || detection.OrderedQuad.Length != 4)
            {
                return Fail(fileName, "No pallet label region was detected.");
            }

            using Mat crop = PerspectiveTransformer.Warp(original, detection.OrderedQuad);
            _exporter.SaveCrop(crop, cropPath);

            IReadOnlyList<Mat> variants = _ocrPreprocessor.BuildVariants(crop);
            OcrResult ocrResult;
            try
            {
                string tempDir = Path.Combine(_settings.OutputPath, "debug", "temp_ocr");
                ocrResult = _ocrEngine.ReadBest(variants, tempDir);
            }
            finally
            {
                foreach (Mat variant in variants)
                {
                    variant.Dispose();
                }
            }

            Point[] polygon = detection.OrderedQuad
                .Select(p => new Point((int)Math.Round(p.X), (int)Math.Round(p.Y)))
                .ToArray();

            _exporter.SaveAnnotatedImage(original, polygon, ocrResult.BestCandidate, annotatedPath);

            return new ProcessingResult
            {
                FileName = fileName,
                Success = true,
                Method = detection.Method ?? string.Empty,
                RawText = ocrResult.RawText,
                CleanedText = ocrResult.CleanedText,
                BestCandidate = ocrResult.BestCandidate,
                Confidence = ocrResult.Confidence,
                AnnotatedImagePath = annotatedPath,
                CropImagePath = cropPath
            };
        }
        catch (Exception ex)
        {
            return Fail(fileName, ex.Message);
        }
    }

    private static ProcessingResult Fail(string fileName, string message)
        => new()
        {
            FileName = fileName,
            Success = false,
            ErrorMessage = message
        };
}
