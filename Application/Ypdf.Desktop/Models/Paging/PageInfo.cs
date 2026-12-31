namespace Ypdf.Desktop.Models.Paging;

internal sealed class PageInfo : IPageInfo
{
    public PageInfo(int pageNumber, float width, float height)
    {
        PageNumber = pageNumber;
        Width = width;
        Height = height;
    }

    public int PageNumber { get; }
    public float Width { get; set; }
    public float Height { get; set; }
}
