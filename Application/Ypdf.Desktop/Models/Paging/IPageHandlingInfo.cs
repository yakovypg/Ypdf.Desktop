namespace Ypdf.Desktop.Models.Paging;

internal interface IPageHandlingInfo
{
    int PageNumber { get; }
    int Position { get; set; }
    int RotationAngle { get; set; }
}
