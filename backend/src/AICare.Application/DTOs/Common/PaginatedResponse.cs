namespace AICare.Application.DTOs.Common;

/// <summary>
/// Generic paginated response wrapper
/// </summary>
/// <typeparam name="T">Type of data being paginated</typeparam>
public class PaginatedResponse<T>
{
    public IEnumerable<T> Data { get; set; } = new List<T>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
}
