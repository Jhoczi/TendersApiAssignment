namespace TendersApiAssignment.Infrastructure.Persistence.Entities;

public class TenderSupplierEntity
{
    public int Id { get; set; }
    public int ExternalId { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public int TenderId { get; set; }
    public TenderEntity Tender { get; set; } = null!;
}