namespace Ypdf.Desktop.Models.Paging;

internal interface IPageInfo
{
    int PageNumber { get; }
    float Width { get; set; }
    float Height { get; set; }
}
