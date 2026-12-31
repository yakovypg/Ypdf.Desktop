using System;
using Ypdf.Core.Design.Pages;
using Ypdf.Desktop.Models.Base;

namespace Ypdf.Desktop.Models.Paging;

internal sealed class PageDivisionInfo : ReactiveModel, IPageDivisionInfo
{
    private bool _executeDivision;
    private PageDivisionOrientation _orientation;
    private int _horizontalDivisionPoint;
    private int _verticalDivisionPoint;

    public PageDivisionInfo(
        int pageNumber,
        float pageWidth,
        float pageHeight,
        PageDivisionOrientation orientation = PageDivisionOrientation.Vertical,
        bool executeDivision = false)
        : this(
            pageNumber,
            pageWidth,
            pageHeight,
            orientation,
            (int)(pageHeight / 2),
            (int)(pageWidth / 2),
            executeDivision)
    {
    }

    public PageDivisionInfo(
        int pageNumber,
        float pageWidth,
        float pageHeight,
        PageDivisionOrientation orientation,
        int horizontalDivisionPoint,
        int verticalDivisionPoint,
        bool executeDivision = false)
    {
        PageNumber = pageNumber;
        PageWidth = pageWidth;
        PageHeight = pageHeight;
        Orientation = orientation;
        HorizontalDivisionPoint = horizontalDivisionPoint;
        VerticalDivisionPoint = verticalDivisionPoint;
        ExecuteDivision = executeDivision;
    }

    public int PageNumber { get; }
    public float PageWidth { get; }
    public float PageHeight { get; }

    public bool ExecuteDivision
    {
        get => _executeDivision;
        set => RaiseAndSetIfChanged(ref _executeDivision, value);
    }

    public PageDivisionOrientation Orientation
    {
        get => _orientation;
        set => RaiseAndSetIfChanged(ref _orientation, value);
    }

    public int HorizontalDivisionPoint
    {
        get => _horizontalDivisionPoint;
        set => RaiseAndSetIfChanged(ref _horizontalDivisionPoint, value);
    }

    public int VerticalDivisionPoint
    {
        get => _verticalDivisionPoint;
        set => RaiseAndSetIfChanged(ref _verticalDivisionPoint, value);
    }

    public string Presenter => $"[{PageNumber}] {(int)PageWidth}x{(int)PageHeight}";

    public PageDivision GetDivision()
    {
        float pageHorizontalCenter = PageWidth / 2;
        float pageVerticalCenter = PageHeight / 2;

        float centerOffset = Orientation switch
        {
            PageDivisionOrientation.Vertical => VerticalDivisionPoint - pageHorizontalCenter,
            PageDivisionOrientation.Horizontal => HorizontalDivisionPoint - pageVerticalCenter,
            _ => throw new NotImplementedException()
        };

        return new PageDivision(PageNumber, Orientation, centerOffset);
    }

    public override string ToString()
    {
        return Presenter;
    }
}
