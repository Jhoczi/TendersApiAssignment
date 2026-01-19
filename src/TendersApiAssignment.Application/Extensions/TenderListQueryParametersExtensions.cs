using TendersApiAssignment.Application.DTOs;

namespace TendersApiAssignment.Application.Extensions;

public static class WonTendersQueryParametersExtensions
{
    public static TenderListQueryParameters AsTenderListQueryParameters(
        this WonTendersQueryParameters query,
        int supplierId)
        => new()
        {
            TenderId = query.TenderId,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            MinPriceEur = query.MinPriceEur,
            MaxPriceEur = query.MaxPriceEur,
            DateFrom = query.DateFrom,
            DateTo = query.DateTo,
            SortBy = query.SortBy,
            SortOrder = query.SortOrder,
            SupplierId = supplierId
        };
}