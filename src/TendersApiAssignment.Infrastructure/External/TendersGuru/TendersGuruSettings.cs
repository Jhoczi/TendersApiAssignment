namespace TendersApiAssignment.Infrastructure.External.TendersGuru;

public class TendersGuruSettings
{
    public const string SectionName = "TendersGuru";
    public string BaseUrl { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 30;
}