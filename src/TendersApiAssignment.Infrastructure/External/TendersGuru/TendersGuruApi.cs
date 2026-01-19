using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using TendersApiAssignment.Infrastructure.External.TendersGuru.Models;

namespace TendersApiAssignment.Infrastructure.External.TendersGuru;

public class TendersGuruApi(HttpClient httpClient, ILogger<TendersGuruApi> logger) : ITendersGuruApi
{
    public async Task<TendersResponseDto?> GetTendersAsync(int page, CancellationToken cancellationToken)
    {
        var url = $"tenders?page={page}";

        try
        {
            using var response = await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            
            response.EnsureSuccessStatusCode();
            
            var result = await response.Content.ReadFromJsonAsync<TendersResponseDto>();
            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex,"An error occured during fetching data from Tenders Guru API:(Page Parameter Value: {Page})", page);
            return null;
        }
    }
}