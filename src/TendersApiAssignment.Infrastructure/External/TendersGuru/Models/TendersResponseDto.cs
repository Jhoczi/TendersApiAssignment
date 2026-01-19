using System.Text.Json.Serialization;

namespace TendersApiAssignment.Infrastructure.External.TendersGuru.Models;

public class TendersResponseDto
{
    [JsonPropertyName("data")]
    public List<TenderDto> Data { get; set; } = [];
    
    [JsonPropertyName("page_count")]
    public int PageCount { get; set; }
    
    [JsonPropertyName("total")]
    public int Total { get; set; }
}