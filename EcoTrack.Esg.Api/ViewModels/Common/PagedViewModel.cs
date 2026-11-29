namespace EcoTrack.Esg.Api.ViewModels.Common;

public class PagedViewModel<T>
{
    public IEnumerable<T> Content { get; set; } = Enumerable.Empty<T>();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalElements { get; set; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalElements / PageSize) : 0;
    public bool First => PageNumber <= 0;
    public bool Last => PageNumber >= TotalPages - 1;

    public static PagedViewModel<T> Create(IEnumerable<T> items, int totalElements, int pageNumber, int pageSize)
    {
        return new PagedViewModel<T>
        {
            Content = items,
            TotalElements = totalElements,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }
}

