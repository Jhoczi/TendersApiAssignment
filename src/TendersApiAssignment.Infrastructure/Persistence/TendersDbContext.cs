using Microsoft.EntityFrameworkCore;
using TendersApiAssignment.Infrastructure.Persistence.Entities;

namespace TendersApiAssignment.Infrastructure.Persistence;

public sealed class TendersDbContext(DbContextOptions<TendersDbContext> options) : DbContext(options)
{
    public DbSet<TenderEntity> Tenders => Set<TenderEntity>();
    public DbSet<TenderSupplierEntity> TenderSuppliers => Set<TenderSupplierEntity>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TendersDbContext).Assembly);
    }
}