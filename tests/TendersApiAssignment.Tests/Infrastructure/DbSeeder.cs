using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TendersApiAssignment.Infrastructure.Persistence;
using TendersApiAssignment.Infrastructure.Persistence.Entities;

namespace TendersApiAssignment.Tests.Infrastructure;

public static class DbSeeder
{
    public static async Task MigrateAndSeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TendersDbContext>();

        await db.Database.MigrateAsync();
        
        db.TenderSuppliers.RemoveRange(db.TenderSuppliers);
        db.Tenders.RemoveRange(db.Tenders);
        await db.SaveChangesAsync();
        
        var t1 = new TenderEntity
        {
            ExternalId = 1001,
            Date = DateTime.SpecifyKind(new DateTime(2023, 05, 03), DateTimeKind.Utc),
            Title = "Tender 1",
            Description = "Desc 1",
            Category = "supplies",
            Currency = "PLN",
            AmountPln = 1000m,
            AmountEuro = 200m,
            UpdatedAtUtc = DateTime.UtcNow,
            TenderSuppliers = new List<TenderSupplierEntity>
            {
                new() { ExternalId = 88, Name = "BioMaxima S.A." },
                new() { ExternalId = 99, Name = "Other Supplier" }
            }
        };

        var t2 = new TenderEntity
        {
            ExternalId = 1002,
            Date = DateTime.SpecifyKind(new DateTime(2023, 06, 01), DateTimeKind.Utc),
            Title = "Tender 2",
            Description = "Desc 2",
            Category = "services",
            Currency = "PLN",
            AmountPln = 500m,
            AmountEuro = 50m,
            UpdatedAtUtc = DateTime.UtcNow,
            TenderSuppliers = new List<TenderSupplierEntity>
            {
                new() { ExternalId = 88, Name = "BioMaxima S.A." }
            }
        };

        var t3 = new TenderEntity
        {
            ExternalId = 1003,
            Date = DateTime.SpecifyKind(new DateTime(2022, 12, 31), DateTimeKind.Utc),
            Title = "Tender 3",
            Description = "Desc 3",
            Category = "supplies",
            Currency = "PLN",
            AmountPln = 9999m,
            AmountEuro = 999m,
            UpdatedAtUtc = DateTime.UtcNow,
            TenderSuppliers = new List<TenderSupplierEntity>
            {
                new() { ExternalId = 77, Name = "Different Supplier" }
            }
        };

        db.Tenders.AddRange(t1, t2, t3);
        await db.SaveChangesAsync();
    }
}