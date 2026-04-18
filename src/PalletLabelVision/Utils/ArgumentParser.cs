namespace PalletLabelVision.Utils;

public static class ArgumentParser
{
    public static Dictionary<string, string> Parse(string[] args)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        for (int i = 0; i < args.Length; i++)
        {
            string token = args[i];

            if (!token.StartsWith("--", StringComparison.Ordinal))
            {
                continue;
            }

            string key = token[2..];

            if (string.Equals(key, "help", StringComparison.OrdinalIgnoreCase))
            {
                result[key] = "true";
                continue;
            }

            if (i + 1 < args.Length && !args[i + 1].StartsWith("--", StringComparison.Ordinal))
            {
                result[key] = args[++i];
            }
            else
            {
                result[key] = "true";
            }
        }

        return result;
    }

    public static void PrintHelp()
    {
        Console.WriteLine("PalletLabel Vision");
        Console.WriteLine();
        Console.WriteLine("Usage:");
        Console.WriteLine("  dotnet run -- --input <path> --output <path> --tessdata <path> --lang <code> --debug <true|false>");
        Console.WriteLine();
        Console.WriteLine("Arguments:");
        Console.WriteLine("  --input <path>       Input image file or folder");
        Console.WriteLine("  --output <path>      Output folder");
        Console.WriteLine("  --tessdata <path>    Path to folder containing *.traineddata");
        Console.WriteLine("  --lang <code>        OCR language code (default: eng)");
        Console.WriteLine("  --debug <true|false> Save debug images (default: true)");
        Console.WriteLine("  --help               Show help");
    }
}
