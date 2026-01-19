using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using TendersApiAssignment.Application.Common;
using TendersApiAssignment.Application.DTOs;
using TendersApiAssignment.Tests.Infrastructure;

namespace TendersApiAssignment.Tests.IntegrationTests;

public class SuppliersEndpointsTests(PostgresTestContainerFixture postgres) : IntegrationTestBase(postgres)
{
    [Fact]
    public async Task GetWonTenders_BySupplierId_Works()
    {
        var res = await Client.GetAsync("/api/suppliers/88/won-tenders?pageNumber=1&pageSize=10");
        res.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await res.Content.ReadFromJsonAsync<PagedResult<TenderResponseDto>>();
        body.Should().NotBeNull();
        body!.Items.Should().NotBeEmpty();
        body.Items.Should().OnlyContain(t => t.Suppliers.Any(s => s.Id == 88));
    }
    
    [Fact]
    public async Task GetWonTenders_Paginates()
    {
        var res = await Client.GetAsync("/api/suppliers/88/won-tenders?pageNumber=1&pageSize=1");
        res.EnsureSuccessStatusCode();

        var body = await res.Content.ReadFromJsonAsync<PagedResult<TenderResponseDto>>();
        body!.Items.Should().HaveCount(1);
        body.TotalItems.Should().BeGreaterThanOrEqualTo(1);
    }
}