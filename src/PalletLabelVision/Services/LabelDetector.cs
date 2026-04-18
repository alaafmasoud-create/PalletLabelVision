using OpenCvSharp;
using PalletLabelVision.Models;

namespace PalletLabelVision.Services;

public sealed class LabelDetector
{
    private readonly AppSettings _settings;

    public LabelDetector(AppSettings settings)
    {
        _settings = settings;
    }

    public LabelDetectionResult Detect(Mat input, string? debugOutputPath = null)
    {
        using Mat resized = ResizeForProcessing(input, _settings.MaxImageSide, out double scale);
        using Mat gray = new();
        Cv2.CvtColor(resized, gray, ColorConversionCodes.BGR2GRAY);

        using Mat blurred = new();
        Cv2.GaussianBlur(gray, blurred, new Size(5, 5), 0);

        using Mat edges = new();
        Cv2.Canny(blurred, edges, 60, 180);

        using Mat morph = new();
        Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new Size(7, 7));
        Cv2.MorphologyEx(edges, morph, MorphTypes.Close, kernel, iterations: 2);
        kernel.Dispose();

        if (!string.IsNullOrWhiteSpace(debugOutputPath))
        {
            Cv2.ImWrite(debugOutputPath, morph);
        }

        Point[][] contours;
        HierarchyIndex[] hierarchy;
        Cv2.FindContours(morph, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

        double imageArea = resized.Width * resized.Height;
        Candidate? best = null;

        foreach (Point[] contour in contours.OrderByDescending(Cv2.ContourArea))
        {
            double contourArea = Cv2.ContourArea(contour);
            double areaRatio = contourArea / imageArea;
            if (areaRatio < _settings.MinContourAreaRatio)
            {
                continue;
            }

            RotatedRect minRect = Cv2.MinAreaRect(contour);
            double rectArea = minRect.Size.Width * minRect.Size.Height;
            if (rectArea <= 1)
            {
                continue;
            }

            double fillRatio = contourArea / rectArea;
            if (fillRatio < 0.45)
            {
                continue;
            }

            Point[] approx = Cv2.ApproxPolyDP(contour, 0.02 * Cv2.ArcLength(contour, true), true);
            Point2f[] quad;

            if (approx.Length == 4 && Cv2.IsContourConvex(approx))
            {
                quad = approx.Select(p => new Point2f(p.X, p.Y)).ToArray();
            }
            else
            {
                quad = minRect.Points();
            }

            quad = OrderClockwise(quad);

            double width = Distance(quad[0], quad[1]);
            double height = Distance(quad[1], quad[2]);
            if (width < 40 || height < 20)
            {
                continue;
            }

            double aspect = Math.Max(width, height) / Math.Max(1.0, Math.Min(width, height));
            if (aspect > 8.5)
            {
                continue;
            }

            Point2f center = new(
                quad.Average(p => p.X),
                quad.Average(p => p.Y));

            Point2f imageCenter = new(resized.Width / 2f, resized.Height / 2f);
            double dist = Distance(center, imageCenter);
            double maxDist = Distance(new Point2f(0, 0), new Point2f(resized.Width, resized.Height));
            double centerScore = 1.0 - (dist / maxDist);

            double score = areaRatio * 0.50 + fillRatio * 0.35 + centerScore * 0.15;

            if (best is null || score > best.Score)
            {
                best = new Candidate
                {
                    Quad = quad.Select(p => new Point2f((float)(p.X / scale), (float)(p.Y / scale))).ToArray(),
                    Score = score
                };
            }
        }

        if (best is null)
        {
            return new LabelDetectionResult
            {
                Success = false,
                Method = "none",
                OrderedQuad = []
            };
        }

        return new LabelDetectionResult
        {
            Success = true,
            Method = "contour+minAreaRect",
            OrderedQuad = best.Quad,
            Score = best.Score
        };
    }

    private static Mat ResizeForProcessing(Mat input, int maxSide, out double scale)
    {
        scale = 1.0;
        int currentMax = Math.Max(input.Width, input.Height);
        if (currentMax <= maxSide)
        {
            return input.Clone();
        }

        scale = maxSide / (double)currentMax;
        int newWidth = (int)Math.Round(input.Width * scale);
        int newHeight = (int)Math.Round(input.Height * scale);

        Mat resized = new();
        Cv2.Resize(input, resized, new Size(newWidth, newHeight), interpolation: InterpolationFlags.Area);
        return resized;
    }

    private static Point2f[] OrderClockwise(Point2f[] pts)
    {
        if (pts.Length != 4)
        {
            throw new ArgumentException("Expected 4 points.");
        }

        Point2f[] ordered = new Point2f[4];

        ordered[0] = pts.OrderBy(p => p.X + p.Y).First();  // top-left
        ordered[2] = pts.OrderByDescending(p => p.X + p.Y).First(); // bottom-right
        ordered[1] = pts.OrderBy(p => p.Y - p.X).First();  // top-right
        ordered[3] = pts.OrderByDescending(p => p.Y - p.X).First(); // bottom-left

        return ordered;
    }

    private static double Distance(Point2f a, Point2f b)
    {
        double dx = a.X - b.X;
        double dy = a.Y - b.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    private sealed class Candidate
    {
        public Point2f[] Quad { get; init; } = [];
        public double Score { get; init; }
    }
}
