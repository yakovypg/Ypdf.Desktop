using Ypdf.Core.Design.Pages;
using Ypdf.Core.Geometry;
using Ypdf.Desktop.Models.Base;

namespace Ypdf.Desktop.Models.Paging;

internal sealed class PageCroppingInfo : ReactiveModel, IPageCroppingInfo
{
    private bool _executeCropping;
    private float _upperRightPointX;
    private float _upperRightPointY;
    private float _lowerLeftPointX;
    private float _lowerLeftPointY;

    public PageCroppingInfo(
        int pageNumber,
        float pageWidth,
        float pageHeight,
        bool executeCropping = false)
        : this(
            pageNumber,
            pageWidth,
            pageHeight,
            pageWidth,
            pageHeight,
            0,
            0,
            executeCropping)
    {
    }

    public PageCroppingInfo(
        int pageNumber,
        float pageWidth,
        float pageHeight,
        float upprerRightPointX,
        float upprerRightPointY,
        float lowerLeftPointX,
        float lowerLeftPointY,
        bool executeCropping = false)
    {
        PageNumber = pageNumber;
        PageWidth = pageWidth;
        PageHeight = pageHeight;
        UpperRightPointX = upprerRightPointX;
        UpperRightPointY = upprerRightPointY;
        LowerLeftPointX = lowerLeftPointX;
        LowerLeftPointY = lowerLeftPointY;
        ExecuteCropping = executeCropping;
    }

    public int PageNumber { get; }
    public float PageWidth { get; }
    public float PageHeight { get; }

    public bool ExecuteCropping
    {
        get => _executeCropping;
        set => RaiseAndSetIfChanged(ref _executeCropping, value);
    }

    public float UpperRightPointX
    {
        get => _upperRightPointX;
        set => RaiseAndSetIfChanged(ref _upperRightPointX, value);
    }

    public float UpperRightPointY
    {
        get => _upperRightPointY;
        set => RaiseAndSetIfChanged(ref _upperRightPointY, value);
    }

    public float LowerLeftPointX
    {
        get => _lowerLeftPointX;
        set => RaiseAndSetIfChanged(ref _lowerLeftPointX, value);
    }

    public float LowerLeftPointY
    {
        get => _lowerLeftPointY;
        set => RaiseAndSetIfChanged(ref _lowerLeftPointY, value);
    }

    public string Presenter => $"[{PageNumber}] {(int)PageWidth}x{(int)PageHeight}";

    public PageCropping GetCropping()
    {
        if (UpperRightPointX < LowerLeftPointX)
            (UpperRightPointX, LowerLeftPointX) = (LowerLeftPointX, UpperRightPointX);

        if (UpperRightPointY < LowerLeftPointY)
            (UpperRightPointY, LowerLeftPointY) = (LowerLeftPointY, UpperRightPointY);

        var lowerLeft = new FloatPoint(LowerLeftPointX, LowerLeftPointY);
        var upperRight = new FloatPoint(UpperRightPointX, UpperRightPointY);

        return new PageCropping(PageNumber, lowerLeft, upperRight);
    }

    public override string ToString()
    {
        return Presenter;
    }
}
