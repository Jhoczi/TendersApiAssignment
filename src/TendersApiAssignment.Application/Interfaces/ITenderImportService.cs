namespace TendersApiAssignment.Application.Interfaces;

public interface ITenderImportService
{
    Task ImportTenderAsync(CancellationToken cancellationToken);
}