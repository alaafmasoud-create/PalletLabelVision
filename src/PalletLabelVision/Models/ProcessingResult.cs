namespace PalletLabelVision.Models;

public sealed class ProcessingResult
{
    public string FileName { get; init; } = string.Empty;
    public bool Success { get; init; }
    public string ErrorMessage { get; init; } = string.Empty;
    public string Method { get; init; } = string.Empty;
    public string RawText { get; init; } = string.Empty;
    public string CleanedText { get; init; } = string.Empty;
    public string BestCandidate { get; init; } = string.Empty;
    public float Confidence { get; init; }
    public string AnnotatedImagePath { get; init; } = string.Empty;
    public string CropImagePath { get; init; } = string.Empty;
}
