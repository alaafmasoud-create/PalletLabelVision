using OpenCvSharp;

namespace PalletLabelVision.Services;

public static class PerspectiveTransformer
{
    public static Mat Warp(Mat input, Point2f[] orderedQuad)
    {
        if (orderedQuad.Length != 4)
        {
            throw new ArgumentException("Expected 4 ordered points.");
        }

        double widthA = Distance(orderedQuad[2], orderedQuad[3]);
        double widthB = Distance(orderedQuad[1], orderedQuad[0]);
        double heightA = Distance(orderedQuad[1], orderedQuad[2]);
        double heightB = Distance(orderedQuad[0], orderedQuad[3]);

        int maxWidth = Math.Max(1, (int)Math.Round(Math.Max(widthA, widthB)));
        int maxHeight = Math.Max(1, (int)Math.Round(Math.Max(heightA, heightB)));

        Point2f[] destination =
        [
            new Point2f(0, 0),
            new Point2f(maxWidth - 1, 0),
            new Point2f(maxWidth - 1, maxHeight - 1),
            new Point2f(0, maxHeight - 1)
        ];

        using Mat transform = Cv2.GetPerspectiveTransform(orderedQuad, destination);
        Mat warped = new();
        Cv2.WarpPerspective(input, warped, transform, new Size(maxWidth, maxHeight), InterpolationFlags.Cubic);

        if (warped.Height > warped.Width)
        {
            Cv2.Rotate(warped, warped, RotateFlags.Rotate90Clockwise);
        }

        return warped;
    }

    private static double Distance(Point2f a, Point2f b)
    {
        double dx = a.X - b.X;
        double dy = a.Y - b.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}
