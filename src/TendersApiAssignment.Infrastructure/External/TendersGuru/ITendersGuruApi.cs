using TendersApiAssignment.Infrastructure.External.TendersGuru.Models;

namespace TendersApiAssignment.Infrastructure.External.TendersGuru;

public interface ITendersGuruApi
{
    Task<TendersResponseDto?> GetTendersAsync(int page, CancellationToken cancellationToken);
}