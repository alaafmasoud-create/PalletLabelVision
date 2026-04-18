using System.Text.RegularExpressions;
using PalletLabelVision.Models;

namespace PalletLabelVision.Services;

public sealed class TextPostProcessor
{
    private readonly Regex[] _preferredPatterns;

    public TextPostProcessor(AppSettings settings)
    {
        _preferredPatterns = settings.PreferredLinePatterns
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Select(p => new Regex(p, RegexOptions.Compiled | RegexOptions.CultureInvariant))
            .ToArray();
    }

    public OcrResult Process(string rawText, float confidence)
    {
        string cleaned = NormalizeText(rawText);
        string[] lines = cleaned
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(l => l.Length >= 3)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        string bestCandidate = SelectBestCandidate(lines);

        return new OcrResult
        {
            RawText = rawText.Trim(),
            CleanedText = cleaned,
            BestCandidate = bestCandidate,
            Confidence = confidence
        };
    }

    private static string NormalizeText(string input)
    {
        string normalized = input.Replace("\r", "\n");
        normalized = Regex.Replace(normalized, @"[^\S\n]+", " ");
        normalized = Regex.Replace(normalized, @"[^\w\s\-\/\.:]", " ");
        normalized = Regex.Replace(normalized, @"\n{2,}", "\n");
        return normalized.Trim();
    }

    private string SelectBestCandidate(string[] lines)
    {
        if (lines.Length == 0)
        {
            return string.Empty;
        }

        var ranked = lines
            .Select(line => new
            {
                Line = line,
                Score = ScoreLine(line)
            })
            .OrderByDescending(x => x.Score)
            .ThenByDescending(x => x.Line.Length)
            .ToArray();

        return ranked[0].Line;
    }

    private int ScoreLine(string line)
    {
        int score = 0;

        if (line.Length >= 6)
        {
            score += 2;
        }

        if (line.Any(char.IsDigit))
        {
            score += 2;
        }

        if (line.Any(char.IsLetter))
        {
            score += 2;
        }

        if (line.Contains('-') || line.Contains('/') || line.Contains(':'))
        {
            score += 1;
        }

        if (_preferredPatterns.Any(regex => regex.IsMatch(line)))
        {
            score += 4;
        }

        return score;
    }
}
