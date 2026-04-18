using OpenCvSharp;

namespace PalletLabelVision.Models;

public sealed class LabelDetectionResult
{
    public bool Success { get; init; }
    public string? Method { get; init; }
    public Point2f[] OrderedQuad { get; init; } = [];
    public double Score { get; init; }
}
