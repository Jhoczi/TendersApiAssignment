namespace TendersApiAssignment.Infrastructure.Persistence.Entities;

public class TenderEntity
{
    public int Id { get; set; }
    public int ExternalId { get; set; }
    
    public DateTime Date { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    public string Category { get; set; } = string.Empty;
    
    public decimal AmountPln { get; set; } 
    public string Currency { get; set; } = string.Empty;
    
    public decimal AmountEuro { get; set; } 
    public DateTime UpdatedAtUtc { get; set; }
    
    public ICollection<TenderSupplierEntity> TenderSuppliers { get; set; }
        = new List<TenderSupplierEntity>();
}