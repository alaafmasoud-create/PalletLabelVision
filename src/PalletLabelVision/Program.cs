using PalletLabelVision.Models;
using PalletLabelVision.Services;
using PalletLabelVision.Utils;

Dictionary<string, string> argsMap = ArgumentParser.Parse(args);

if (argsMap.ContainsKey("help"))
{
    ArgumentParser.PrintHelp();
    return;
}

string projectRoot = PathHelper.FindProjectRoot();
string configPath = Path.Combine(projectRoot, "config", "appsettings.json");

AppSettings settings = AppConfigLoader.Load(configPath, argsMap);

settings.InputPath = PathHelper.ResolveFromProjectRoot(projectRoot, settings.InputPath);
settings.OutputPath = PathHelper.ResolveFromProjectRoot(projectRoot, settings.OutputPath);
settings.TessdataPath = PathHelper.ResolveFromProjectRoot(projectRoot, settings.TessdataPath);

if (!Directory.Exists(settings.TessdataPath))
{
    Console.Error.WriteLine($"[ERROR] Tessdata folder was not found: {settings.TessdataPath}");
    Environment.ExitCode = 1;
    return;
}

string[] imageFiles = PathHelper.EnumerateImageFiles(settings.InputPath)
    .OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
    .ToArray();

if (imageFiles.Length == 0)
{
    Console.Error.WriteLine($"[ERROR] No input images found at: {settings.InputPath}");
    Environment.ExitCode = 1;
    return;
}

Console.WriteLine("PalletLabel Vision");
Console.WriteLine("------------------");
Console.WriteLine($"Project root : {projectRoot}");
Console.WriteLine($"Input        : {settings.InputPath}");
Console.WriteLine($"Output       : {settings.OutputPath}");
Console.WriteLine($"Tessdata     : {settings.TessdataPath}");
Console.WriteLine($"Language     : {settings.Language}");
Console.WriteLine($"Debug images : {settings.SaveDebugImages}");
Console.WriteLine($"Images found : {imageFiles.Length}");
Console.WriteLine();

ResultExporter exporter = new(settings.OutputPath);
LabelDetector labelDetector = new(settings);
OcrPreprocessor preprocessor = new(settings);
using OcrEngineService ocrEngine = new(settings);
ImageBatchProcessor processor = new(settings, labelDetector, preprocessor, ocrEngine, exporter);

List<ProcessingResult> results = [];

foreach (string imagePath in imageFiles)
{
    Console.WriteLine($"[INFO] Processing {Path.GetFileName(imagePath)} ...");
    ProcessingResult result = processor.Process(imagePath);
    results.Add(result);

    if (result.Success)
    {
        Console.WriteLine($"       OK | Candidate: {result.BestCandidate} | Confidence: {result.Confidence:0.000}");
    }
    else
    {
        Console.WriteLine($"       FAIL | {result.ErrorMessage}");
    }
}

exporter.WriteCsv(results);

int successCount = results.Count(r => r.Success);
int failCount = results.Count - successCount;

Console.WriteLine();
Console.WriteLine("Finished.");
Console.WriteLine($"Successful : {successCount}");
Console.WriteLine($"Failed     : {failCount}");
Console.WriteLine($"CSV        : {Path.Combine(settings.OutputPath, "results.csv")}");
