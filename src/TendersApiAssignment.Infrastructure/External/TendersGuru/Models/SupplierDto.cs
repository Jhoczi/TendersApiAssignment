using System.Text.Json.Serialization;

namespace TendersApiAssignment.Infrastructure.External.TendersGuru.Models;

public class SupplierDto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}