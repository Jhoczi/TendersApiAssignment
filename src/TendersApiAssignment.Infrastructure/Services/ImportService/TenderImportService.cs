using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TendersApiAssignment.Application.Interfaces;
using TendersApiAssignment.Infrastructure.External.TendersGuru;
using TendersApiAssignment.Infrastructure.External.TendersGuru.Models;
using TendersApiAssignment.Infrastructure.Persistence;
using TendersApiAssignment.Infrastructure.Persistence.Entities;

namespace TendersApiAssignment.Infrastructure.Services.ImportService;

public class TenderImportService(
    ITendersGuruApi tendersGuruApi,
    TendersDbContext dbContext,
    IOptions<TenderImportSettings> options,
    ILogger<TenderImportService> logger)
    : ITenderImportService
{
    private readonly TenderImportSettings _importSettings = options.Value;

    public async Task ImportTenderAsync(CancellationToken cancellationToken)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);

        logger.LogInformation(
            "Importing Tenders started. Config: Batch={Batch}, Delay={Delay}ms",
            _importSettings.BatchSize,
            _importSettings.DelayBetweenBatchesMs);

        var allPages = Enumerable.Range(1, _importSettings.MaxPages);
        var chunks = allPages.Chunk(_importSettings.BatchSize);

        foreach (var chunk in chunks)
        {
            if (cancellationToken.IsCancellationRequested) break;

            logger.LogInformation("Processing batch of pages: {Pages}", string.Join(", ", chunk));

            try
            {
                var downloadTasks = chunk.Select(i => FetchPageSafeAsync(i, cancellationToken));
                var results = await Task.WhenAll(downloadTasks);

                var allTendersInBatch = results
                    .Where(r => r != null && r.Data != null)
                    .SelectMany(r => r!.Data!)
                    .ToList();

                if (allTendersInBatch.Count == 0)
                {
                    logger.LogWarning("Batch returned no data. Continuing...");
                    continue;
                }

                await ProcessAndSaveBatchAsync(allTendersInBatch, cancellationToken);

                await Task.Delay(_importSettings.DelayBetweenBatchesMs, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Critical error processing batch.");
                dbContext.ChangeTracker.Clear();
            }
        }

        logger.LogInformation("Importing Tenders finished.");
    }

    private async Task ProcessAndSaveBatchAsync(List<TenderDto> tenders, CancellationToken cancellationToken)
    {
        var newCount = 0;
        var updatedCount = 0;

        foreach (var tenderDto in tenders)
        {
            if (!int.TryParse(tenderDto.Id, out var externalId))
            {
                logger.LogError("Non-numeric tender id from upstream: {Id}. Aborting import.", tenderDto.Id);
                throw new InvalidOperationException($"Non-numeric tender id: {tenderDto.Id}");
            }

            var existingTender = await dbContext.Tenders
                .Include(t => t.TenderSuppliers)
                .FirstOrDefaultAsync(t => t.ExternalId == externalId, cancellationToken);

            var amountPln = ParseCurrency(tenderDto.AwardedValue);
            var amountEur = ParseCurrency(tenderDto.AwardedValueEur);

            if (existingTender == null)
            {
                var newEntity = CreateTenderEntity(tenderDto, externalId, amountPln, amountEur);
                dbContext.Tenders.Add(newEntity);
                newCount++;
            }
            else
            {
                UpdateTenderEntity(existingTender, tenderDto, amountPln, amountEur);
                updatedCount++;
            }
        }

        if (newCount > 0 || updatedCount > 0)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Batch Saved: {New} new, {Upd} updated.", newCount, updatedCount);
        }
    }

    private static TenderEntity CreateTenderEntity(TenderDto dto, int externalId, decimal pln, decimal eur)
    {
        var entity = new TenderEntity
        {
            ExternalId = externalId,
            Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc),
            Title = dto.Title ?? string.Empty,
            Description = dto.Description ?? string.Empty,
            Category = dto.Category ?? string.Empty,
            Currency = dto.AwardedCurrency ?? "PLN",
            AmountPln = pln,
            AmountEuro = eur,
            UpdatedAtUtc = DateTime.UtcNow
        };

        if (dto.Awarded == null) 
            return entity;
        
        var seen = new HashSet<int>();
            
        foreach (var award in dto.Awarded)
        {
            foreach (var supplier in award.Suppliers)
            {
                if (!seen.Add(supplier.Id))
                    continue;
                    
                entity.TenderSuppliers.Add(new TenderSupplierEntity
                {
                    ExternalId = supplier.Id,
                    Name = supplier.Name
                });
            }
        }

        return entity;
    }

    private static void UpdateTenderEntity(TenderEntity entity, TenderDto dto, decimal pln, decimal eur)
    {
        entity.Date = DateTime.SpecifyKind(dto.Date, DateTimeKind.Utc);
        entity.Title = dto.Title ?? string.Empty;
        entity.Description = dto.Description ?? string.Empty;
        entity.Category = dto.Category ?? string.Empty;

        entity.Currency = dto.AwardedCurrency ?? "PLN";
        entity.AmountPln = pln;
        entity.AmountEuro = eur;

        entity.UpdatedAtUtc = DateTime.UtcNow;
        
        entity.TenderSuppliers.Clear();

        if (dto.Awarded == null)
            return;

        var seen = new HashSet<int>();

        foreach (var award in dto.Awarded)
        {
            foreach (var supplier in award.Suppliers)
            {
                if (!seen.Add(supplier.Id))
                    continue;

                entity.TenderSuppliers.Add(new TenderSupplierEntity
                {
                    ExternalId = supplier.Id,
                    Name = supplier.Name ?? string.Empty
                });
            }
        }
    }

    private async Task<TendersResponseDto?> FetchPageSafeAsync(int page, CancellationToken cancellationToken)
    {
        try
        {
            return await tendersGuruApi.GetTendersAsync(page, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch page {Page}", page);
            return null;
        }
    }

    private static decimal ParseCurrency(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0;

        if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
            return result;

        return 0;
    }
}