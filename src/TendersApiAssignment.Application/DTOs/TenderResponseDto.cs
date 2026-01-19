namespace TendersApiAssignment.Application.DTOs;

public class TenderResponseDto
{
    // [INFO]: Represents Tender Guru API's Id
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal AmountEur { get; set; }
    public List<SupplierDto> Suppliers { get; set; } = [];
}