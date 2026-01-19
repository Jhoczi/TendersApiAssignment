using System.Text.Json.Serialization;

namespace TendersApiAssignment.Infrastructure.External.TendersGuru.Models;

public class AwardedDto
{
    [JsonPropertyName("suppliers")]
    public List<SupplierDto> Suppliers { get; set; } = new();
}