using System.Text.Json.Serialization;

namespace TendersApiAssignment.Infrastructure.External.TendersGuru.Models;

public class TenderDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("date")]
    public DateTime Date { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }
    
    [JsonPropertyName("category")]
    public string? Category { get; set; }
    
    [JsonPropertyName("awarded_value")]
    public string? AwardedValue { get; set; } 

    [JsonPropertyName("awarded_currency")]
    public string? AwardedCurrency { get; set; }

    [JsonPropertyName("awarded_value_eur")]
    public string? AwardedValueEur { get; set; }
    
    [JsonPropertyName("awarded")]
    public List<AwardedDto> Awarded { get; set; } = [];
}