using System.Text.Json;
using PalletLabelVision.Models;

namespace PalletLabelVision.Services;

public static class AppConfigLoader
{
    public static AppSettings Load(string configPath, IReadOnlyDictionary<string, string> args)
    {
        AppSettings settings = new();

        if (File.Exists(configPath))
        {
            string json = File.ReadAllText(configPath);
            AppSettings? loaded = JsonSerializer.Deserialize<AppSettings>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (loaded is not null)
            {
                settings = loaded;
            }
        }

        if (args.TryGetValue("input", out string? input))
        {
            settings.InputPath = input;
        }

        if (args.TryGetValue("output", out string? output))
        {
            settings.OutputPath = output;
        }

        if (args.TryGetValue("tessdata", out string? tessdata))
        {
            settings.TessdataPath = tessdata;
        }

        if (args.TryGetValue("lang", out string? lang))
        {
            settings.Language = lang;
        }

        if (args.TryGetValue("debug", out string? debugValue) && bool.TryParse(debugValue, out bool debug))
        {
            settings.SaveDebugImages = debug;
        }

        return settings;
    }
}
