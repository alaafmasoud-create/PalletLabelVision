namespace PalletLabelVision.Models;

public sealed class OcrResult
{
    public string RawText { get; init; } = string.Empty;
    public string CleanedText { get; init; } = string.Empty;
    public string BestCandidate { get; init; } = string.Empty;
    public float Confidence { get; init; }
}
