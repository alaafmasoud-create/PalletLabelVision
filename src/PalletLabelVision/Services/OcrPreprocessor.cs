using OpenCvSharp;
using PalletLabelVision.Models;

namespace PalletLabelVision.Services;

public sealed class OcrPreprocessor
{
    private readonly AppSettings _settings;

    public OcrPreprocessor(AppSettings settings)
    {
        _settings = settings;
    }

    public IReadOnlyList<Mat> BuildVariants(Mat crop)
    {
        List<Mat> variants = [];

        Mat baseGray = new();
        if (crop.Channels() == 3)
        {
            Cv2.CvtColor(crop, baseGray, ColorConversionCodes.BGR2GRAY);
        }
        else
        {
            baseGray = crop.Clone();
        }

        Mat normalized = new();
        Cv2.EqualizeHist(baseGray, normalized);

        Mat enlarged = new();
        Cv2.Resize(normalized, enlarged, new Size(), _settings.OcrUpscaleFactor, _settings.OcrUpscaleFactor, InterpolationFlags.Cubic);

        Mat denoised = new();
        Cv2.GaussianBlur(enlarged, denoised, new Size(3, 3), 0);

        Mat otsu = new();
        Cv2.Threshold(denoised, otsu, 0, 255, ThresholdTypes.Binary | ThresholdTypes.Otsu);

        Mat inverted = new();
        Cv2.BitwiseNot(otsu, inverted);

        Mat adaptive = new();
        Cv2.AdaptiveThreshold(denoised, adaptive, 255, AdaptiveThresholdTypes.GaussianC, ThresholdTypes.Binary, 31, 11);

        variants.Add(otsu);
        variants.Add(inverted);
        variants.Add(adaptive);

        baseGray.Dispose();
        normalized.Dispose();
        enlarged.Dispose();
        denoised.Dispose();

        return variants;
    }
}
