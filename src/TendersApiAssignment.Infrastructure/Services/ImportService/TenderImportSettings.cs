namespace TendersApiAssignment.Infrastructure.Services.ImportService;

public class TenderImportSettings
{
    public const string SectionName = "TenderImport";

    public int BatchSize { get; set; } = 10;
    public int DelayBetweenBatchesMs { get; set; } = 2000;
    public int MaxPages { get; set; } = 100;
}