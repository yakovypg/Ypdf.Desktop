using System;
using Ypdf.Core.Geometry;

namespace Ypdf.Desktop.Infrastructure.Geometry;

internal static class BoundedRectangle
{
    public static FloatRectangle FromRectangle(FloatRectangle rect)
    {
        return FromPoints([rect.TopLeft, rect.TopRight, rect.BottomRight, rect.BottomLeft]);
    }

    public static FloatRectangle FromPoints(params ReadOnlySpan<FloatPoint> points)
    {
        if (points.Length < 2)
            throw new ArgumentException("At least two points are required.", nameof(points));

        float minX = points[0].X;
        float maxX = points[0].X;
        float minY = points[0].Y;
        float maxY = points[0].Y;

        for (int i = 1; i < points.Length; ++i)
        {
            FloatPoint p = points[i];

            if (p.X < minX)
                minX = p.X;

            if (p.X > maxX)
                maxX = p.X;

            if (p.Y < minY)
                minY = p.Y;

            if (p.Y > maxY)
                maxY = p.Y;
        }

        var topLeft = new FloatPoint(minX, maxY);
        var bottomRight = new FloatPoint(maxX, minY);

        return new FloatRectangle(topLeft, bottomRight);
    }
}
