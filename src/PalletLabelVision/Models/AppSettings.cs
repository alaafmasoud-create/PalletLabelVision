namespace PalletLabelVision.Models;

public sealed class AppSettings
{
    public string InputPath { get; set; } = "../../samples/input";
    public string OutputPath { get; set; } = "../../outputs";
    public string TessdataPath { get; set; } = "../../tessdata";
    public string Language { get; set; } = "eng";
    public bool SaveDebugImages { get; set; } = true;
    public int MaxImageSide { get; set; } = 1400;
    public double MinContourAreaRatio { get; set; } = 0.02;
    public int OcrUpscaleFactor { get; set; } = 2;
    public string CharacterWhitelist { get; set; } = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-_/.:";
    public string[] PreferredLinePatterns { get; set; } = [];
}
