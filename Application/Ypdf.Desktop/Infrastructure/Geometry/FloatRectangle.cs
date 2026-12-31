using System;
using Ypdf.Core.Geometry;

namespace Ypdf.Desktop.Infrastructure.Geometry;

internal readonly record struct FloatRectangle
{
    public FloatRectangle(FloatPoint topLeft, FloatPoint bottomRight)
    {
        if (topLeft.X == bottomRight.X || topLeft.Y == bottomRight.Y)
            throw new ArgumentException("Rectangle cannot have zero width or height.");

        TopLeft = topLeft;
        BottomRight = bottomRight;
        CoordinatesMirroring = GetCoordinatesMirroring(topLeft, bottomRight);

        float width = Math.Abs(topLeft.X - bottomRight.X);

        BottomLeft = CoordinatesMirroring == CoordinatesMirroring.MirrorX ||
                     CoordinatesMirroring == CoordinatesMirroring.MirrorXY
            ? new FloatPoint(BottomRight.X + width, BottomRight.Y)
            : new FloatPoint(BottomRight.X - width, BottomRight.Y);

        TopRight = CoordinatesMirroring == CoordinatesMirroring.MirrorX ||
                   CoordinatesMirroring == CoordinatesMirroring.MirrorXY
            ? new FloatPoint(TopLeft.X - width, TopLeft.Y)
            : new FloatPoint(TopLeft.X + width, TopLeft.Y);
    }

    public FloatRectangle(FloatPoint topLeft, FloatPoint topRight, FloatPoint bottomRight, FloatPoint bottomLeft)
    {
        TopLeft = topLeft;
        TopRight = topRight;
        BottomRight = bottomRight;
        BottomLeft = bottomLeft;
        CoordinatesMirroring = GetCoordinatesMirroring(topLeft, bottomRight);
    }

    public FloatPoint TopLeft { get; }
    public FloatPoint TopRight { get; }
    public FloatPoint BottomRight { get; }
    public FloatPoint BottomLeft { get; }
    public CoordinatesMirroring CoordinatesMirroring { get; }

    public float Width => Distance(TopLeft, TopRight);
    public float Height => Distance(TopLeft, BottomLeft);

    private static CoordinatesMirroring GetCoordinatesMirroring(FloatPoint topLeft, FloatPoint bottomRight)
    {
        bool isXMirrored = topLeft.X > bottomRight.X;
        bool isYMirrored = topLeft.Y < bottomRight.Y;

        return (isXMirrored, isYMirrored) switch
        {
            (false, false) => CoordinatesMirroring.Normal,
            (true, true) => CoordinatesMirroring.MirrorXY,
            (true, false) => CoordinatesMirroring.MirrorX,
            (false, true) => CoordinatesMirroring.MirrorY
        };
    }

    private static float Distance(FloatPoint a, FloatPoint b)
    {
        double distance = Math.Sqrt(
            Math.Pow(b.X - a.X, 2) +
            Math.Pow(b.Y - a.Y, 2));

        return Convert.ToSingle(distance);
    }
}
