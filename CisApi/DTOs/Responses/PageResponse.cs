namespace CisApi.DTOs.Responses;

public class PageResponse<T>
{
    public IEnumerable<T> Content { get; set; } = new List<T>();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public long TotalElements { get; set; }
    public int TotalPages { get; set; }
    public bool Last { get; set; }
}