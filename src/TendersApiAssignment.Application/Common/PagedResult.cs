namespace TendersApiAssignment.Application.Common;

public class PagedResult<TModelResult>(List<TModelResult> items, int totalItems, int pageNumber, int pageSize)
{
    public List<TModelResult> Items { get; set; } = items;
    public int TotalItems { get; set; } = totalItems;
    public int PageNumber { get; set; } = pageNumber;
    public int PageSize { get; set; } = pageSize;
    public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);
}