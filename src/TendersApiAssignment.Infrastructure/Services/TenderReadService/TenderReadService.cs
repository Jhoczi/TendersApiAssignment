using Microsoft.EntityFrameworkCore;
using TendersApiAssignment.Application.Common;
using TendersApiAssignment.Application.DTOs;
using TendersApiAssignment.Application.Interfaces;
using TendersApiAssignment.Infrastructure.Persistence;
using TendersApiAssignment.Infrastructure.Persistence.Entities;

namespace TendersApiAssignment.Infrastructure.Services.TenderReadService;

public class TenderReadService(TendersDbContext dbContext) : ITenderReadService
{
    public async Task<PagedResult<TenderResponseDto>> GetTendersAsync(TenderListQueryParameters listQuery)
    {
        var baseQuery = dbContext.Tenders.AsNoTracking();
        
        if (listQuery.TenderId.HasValue)
            baseQuery = baseQuery.Where(t => t.ExternalId == listQuery.TenderId.Value);
        
        if (listQuery.MinPriceEur.HasValue)
            baseQuery = baseQuery.Where(t => t.AmountEuro >= listQuery.MinPriceEur.Value);

        if (listQuery.MaxPriceEur.HasValue)
            baseQuery = baseQuery.Where(t => t.AmountEuro <= listQuery.MaxPriceEur.Value);

        if (listQuery.DateFrom.HasValue)
        {
            var fromUtc = DateTime.SpecifyKind(listQuery.DateFrom.Value, DateTimeKind.Utc);
            baseQuery = baseQuery.Where(t => t.Date >= fromUtc);
        }

        if (listQuery.DateTo.HasValue)
        {
            var toUtc = DateTime.SpecifyKind(listQuery.DateTo.Value, DateTimeKind.Utc);
            baseQuery = baseQuery.Where(t => t.Date <= toUtc);
        }

        if (listQuery.SupplierId.HasValue)
            baseQuery = baseQuery.Where(t => t.TenderSuppliers.Any(s => s.ExternalId == listQuery.SupplierId.Value));

        baseQuery = ApplySorting(baseQuery, listQuery);
        
        var totalItems = await baseQuery.CountAsync();
        
        var entities = await baseQuery
            .Include(t => t.TenderSuppliers)
            .Skip((listQuery.PageNumber - 1) * listQuery.PageSize)
            .Take(listQuery.PageSize)
            .ToListAsync();

        var items = entities.Select(MapToDto).ToList();
        return new PagedResult<TenderResponseDto>(items, totalItems, listQuery.PageNumber, listQuery.PageSize); 
    }

    public async Task<TenderResponseDto?> GetTenderByIdAsync(int id)
    {
        var entity = await dbContext.Tenders
            .AsNoTracking()
            .Include(t => t.TenderSuppliers)
            .FirstOrDefaultAsync(t => t.ExternalId == id);

        return entity == null ? null : MapToDto(entity);
    }

    private static IQueryable<TenderEntity> ApplySorting(IQueryable<TenderEntity> query, TenderListQueryParameters p)
    {
        return p.SortBy switch
        {
            TenderSortBy.PriceEur => p.SortOrder == SortOrder.Desc
                ? query.OrderByDescending(t => t.AmountEuro).ThenByDescending(t => t.ExternalId)
                : query.OrderBy(t => t.AmountEuro).ThenBy(t => t.ExternalId),

            TenderSortBy.Date => p.SortOrder == SortOrder.Desc
                ? query.OrderByDescending(t => t.Date).ThenByDescending(t => t.ExternalId)
                : query.OrderBy(t => t.Date).ThenBy(t => t.ExternalId),

            _ => query.OrderByDescending(t => t.Date).ThenByDescending(t => t.ExternalId)
        };
    }
    
    private static TenderResponseDto MapToDto(TenderEntity entity)
    {
        return new TenderResponseDto
        {
            Id = entity.ExternalId,
            Date = entity.Date,
            Title = entity.Title,
            Description = entity.Description,
            AmountEur = entity.AmountEuro,
            Suppliers = entity.TenderSuppliers.Select(s => new SupplierDto { Id = s.ExternalId, Name = s.Name }).ToList()
        };
    }
}