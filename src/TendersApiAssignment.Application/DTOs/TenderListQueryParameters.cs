using TendersApiAssignment.Application.Common;

namespace TendersApiAssignment.Application.DTOs;

public class TenderListQueryParameters
{
    public int? TenderId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public decimal? MinPriceEur { get; set; }
    public decimal? MaxPriceEur { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public int? SupplierId { get; set; }
    public TenderSortBy SortBy { get; set; } = TenderSortBy.Date;
    public SortOrder SortOrder { get; set; } = SortOrder.Desc;
}