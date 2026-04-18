using System.Text;
using OpenCvSharp;
using PalletLabelVision.Models;

namespace PalletLabelVision.Services;

public sealed class ResultExporter
{
    private readonly string _outputRoot;
    private readonly string _annotatedDir;
    private readonly string _cropsDir;
    private readonly string _debugDir;

    public ResultExporter(string outputRoot)
    {
        _outputRoot = outputRoot;
        _annotatedDir = Path.Combine(outputRoot, "annotated");
        _cropsDir = Path.Combine(outputRoot, "crops");
        _debugDir = Path.Combine(outputRoot, "debug");

        Directory.CreateDirectory(_outputRoot);
        Directory.CreateDirectory(_annotatedDir);
        Directory.CreateDirectory(_cropsDir);
        Directory.CreateDirectory(_debugDir);
    }

    public string BuildAnnotatedPath(string fileNameWithoutExtension)
        => Path.Combine(_annotatedDir, $"{fileNameWithoutExtension}_annotated.png");

    public string BuildCropPath(string fileNameWithoutExtension)
        => Path.Combine(_cropsDir, $"{fileNameWithoutExtension}_crop.png");

    public string BuildDebugPath(string fileNameWithoutExtension)
        => Path.Combine(_debugDir, $"{fileNameWithoutExtension}_edges.png");

    public void SaveAnnotatedImage(Mat original, Point[] polygon, string labelText, string outputPath)
    {
        using Mat annotated = original.Clone();
        Cv2.Polylines(annotated, [polygon], true, new Scalar(0, 255, 0), 3);

        int boxHeight = 48;
        Cv2.Rectangle(annotated, new Rect(10, 10, Math.Min(annotated.Width - 20, 1000), boxHeight), new Scalar(0, 0, 0), -1);
        Cv2.PutText(
            annotated,
            string.IsNullOrWhiteSpace(labelText) ? "OCR: <empty>" : $"OCR: {labelText}",
            new Point(20, 42),
            HersheyFonts.HersheySimplex,
            0.9,
            new Scalar(255, 255, 255),
            2);

        Cv2.ImWrite(outputPath, annotated);
    }

    public void SaveCrop(Mat crop, string outputPath)
    {
        Cv2.ImWrite(outputPath, crop);
    }

    public void WriteCsv(IEnumerable<ProcessingResult> results)
    {
        string outputPath = Path.Combine(_outputRoot, "results.csv");
        StringBuilder sb = new();
        sb.AppendLine("FileName,Success,Method,Confidence,BestCandidate,CleanedText,RawText,AnnotatedImagePath,CropImagePath,ErrorMessage");

        foreach (ProcessingResult item in results)
        {
            sb.AppendLine(string.Join(",",
                Escape(item.FileName),
                Escape(item.Success.ToString()),
                Escape(item.Method),
                Escape(item.Confidence.ToString("0.0000", System.Globalization.CultureInfo.InvariantCulture)),
                Escape(item.BestCandidate),
                Escape(item.CleanedText),
                Escape(item.RawText),
                Escape(item.AnnotatedImagePath),
                Escape(item.CropImagePath),
                Escape(item.ErrorMessage)));
        }

        File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);
    }

    private static string Escape(string? value)
    {
        string safe = value ?? string.Empty;
        safe = safe.Replace("\"", "\"\"");
        return $"\"{safe}\"";
    }
}
