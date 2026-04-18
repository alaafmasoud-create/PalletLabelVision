namespace PalletLabelVision.Utils;

public static class PathHelper
{
    public static string ResolveFromProjectRoot(string projectRoot, string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return projectRoot;
        }

        if (Path.IsPathRooted(path))
        {
            return Path.GetFullPath(path);
        }

        return Path.GetFullPath(Path.Combine(projectRoot, path));
    }

    public static string FindProjectRoot()
    {
        string[] startingPoints =
        [
            Directory.GetCurrentDirectory(),
            AppContext.BaseDirectory
        ];

        foreach (string start in startingPoints.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            DirectoryInfo? dir = new(start);

            while (dir is not null)
            {
                string csproj = Path.Combine(dir.FullName, "PalletLabelVision.csproj");
                string config = Path.Combine(dir.FullName, "config", "appsettings.json");

                if (File.Exists(csproj) && File.Exists(config))
                {
                    return dir.FullName;
                }

                dir = dir.Parent;
            }
        }

        return Directory.GetCurrentDirectory();
    }

    public static IEnumerable<string> EnumerateImageFiles(string inputPath)
    {
        string[] allowedExtensions =
        [
            ".jpg", ".jpeg", ".png", ".bmp", ".tif", ".tiff"
        ];

        if (File.Exists(inputPath))
        {
            string ext = Path.GetExtension(inputPath);
            if (allowedExtensions.Contains(ext, StringComparer.OrdinalIgnoreCase))
            {
                yield return inputPath;
            }
            yield break;
        }

        if (!Directory.Exists(inputPath))
        {
            yield break;
        }

        foreach (string file in Directory.EnumerateFiles(inputPath, "*.*", SearchOption.TopDirectoryOnly))
        {
            string ext = Path.GetExtension(file);
            if (allowedExtensions.Contains(ext, StringComparer.OrdinalIgnoreCase))
            {
                yield return file;
            }
        }
    }
}
