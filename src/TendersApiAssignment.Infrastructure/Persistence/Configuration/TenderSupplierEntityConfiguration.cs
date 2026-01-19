using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TendersApiAssignment.Infrastructure.Persistence.Entities;

namespace TendersApiAssignment.Infrastructure.Persistence.Configuration;

public class TenderSupplierEntityConfiguration : IEntityTypeConfiguration<TenderSupplierEntity>
{
    public void Configure(EntityTypeBuilder<TenderSupplierEntity> builder)
    {
        builder.HasKey(t => t.Id);
        builder
            .Property(t => t.Name)
            .IsRequired();
        
        builder.HasIndex(t => t.ExternalId);
        
        builder
            .HasIndex(t => new { t.TenderId, t.ExternalId })
            .IsUnique();
    }
}