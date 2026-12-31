using System;
using Ypdf.Desktop.Models.Base;

namespace Ypdf.Desktop.Models.Paging;

internal sealed class PageHandlingInfo : ReactiveModel
{
    private int _position;
    private int _rotationAngle;

    public PageHandlingInfo(int pageNumber, int position, int rotationAngle = 0)
    {
        PageNumber = pageNumber;
        Position = position;
        RotationAngle = rotationAngle;
    }

    public int PageNumber { get; }

    public int Position
    {
        get => _position;
        set => RaiseAndSetIfChanged(ref _position, value);
    }

    public int RotationAngle
    {
        get => _rotationAngle;
        set
        {
            value -= value % 90;
            value %= 360;

            if (value < 0)
                value += 360;

            RaiseAndSetIfChanged(ref _rotationAngle, value);
        }
    }

    public static bool operator ==(PageHandlingInfo? left, PageHandlingInfo? right)
    {
        return (left is null && right is null)
            || (left?.Equals(right) ?? false);
    }

    public static bool operator !=(PageHandlingInfo? left, PageHandlingInfo? right)
    {
        return !(left == right);
    }

    public void TurnRight90()
    {
        RotationAngle -= 90;
    }

    public void TurnLeft90()
    {
        RotationAngle += 90;
    }

    public override bool Equals(object? obj)
    {
        return obj is PageHandlingInfo other
            && PageNumber == other.PageNumber
            && Position == other.Position
            && RotationAngle == other.RotationAngle;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PageNumber, Position, RotationAngle);
    }
}
