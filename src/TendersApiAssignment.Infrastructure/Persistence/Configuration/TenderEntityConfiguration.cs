using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TendersApiAssignment.Infrastructure.Persistence.Entities;

namespace TendersApiAssignment.Infrastructure.Persistence.Configuration;

public class TenderEntityConfiguration : IEntityTypeConfiguration<TenderEntity>
{
    public void Configure(EntityTypeBuilder<TenderEntity> builder)
    {
        builder.HasKey(t => t.Id);
        
        builder.HasIndex(t => t.ExternalId)
            .IsUnique();
        builder
            .HasIndex(t => t.Date);
        builder
            .HasIndex(t => t.AmountEuro);
        
        builder
            .Property(t => t.Title)
            .IsRequired();
        
        builder
            .Property(t => t.Description)
            .IsRequired();
        builder
            .Property(t => t.Category)
            .IsRequired();
        
        builder
            .Property(t => t.Currency)
            .HasMaxLength(3);

        builder
            .Property(t => t.AmountPln)
            .HasPrecision(18, 2)
            .IsRequired();
        builder
            .Property(t => t.AmountEuro)
            .HasPrecision(18, 2)
            .IsRequired();
        
        builder.HasMany(t => t.TenderSuppliers)
            .WithOne(t => t.Tender)
            .HasForeignKey(t => t.TenderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}