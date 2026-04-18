using OpenCvSharp;
using PalletLabelVision.Models;
using Tesseract;

namespace PalletLabelVision.Services;

public sealed class OcrEngineService : IDisposable
{
    private readonly TesseractEngine _engine;
    private readonly TextPostProcessor _postProcessor;

    public OcrEngineService(AppSettings settings)
    {
        _engine = new TesseractEngine(settings.TessdataPath, settings.Language, EngineMode.LstmOnly);
        _engine.SetVariable("tessedit_char_whitelist", settings.CharacterWhitelist);
        _postProcessor = new TextPostProcessor(settings);
    }

    public OcrResult ReadBest(IReadOnlyList<Mat> variants, string tempFolder)
    {
        if (variants.Count == 0)
        {
            return new OcrResult();
        }

        Directory.CreateDirectory(tempFolder);

        string bestRaw = string.Empty;
        float bestConfidence = -1f;

        for (int i = 0; i < variants.Count; i++)
        {
            string tempFile = Path.Combine(tempFolder, $"ocr_variant_{Guid.NewGuid():N}_{i}.png");
            try
            {
                Cv2.ImWrite(tempFile, variants[i]);
                using Pix pix = Pix.LoadFromFile(tempFile);
                using Page page = _engine.Process(pix, PageSegMode.SingleBlock);

                string text = page.GetText() ?? string.Empty;
                float confidence = page.GetMeanConfidence();

                if (confidence > bestConfidence || (confidence >= bestConfidence && text.Length > bestRaw.Length))
                {
                    bestConfidence = confidence;
                    bestRaw = text;
                }
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
        }

        return _postProcessor.Process(bestRaw, bestConfidence < 0 ? 0 : bestConfidence);
    }

    public void Dispose()
    {
        _engine.Dispose();
    }
}
