using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using TendersApiAssignment.Application.Common;
using TendersApiAssignment.Application.DTOs;
using TendersApiAssignment.Tests.Infrastructure;

namespace TendersApiAssignment.Tests.IntegrationTests;

public class TendersEndpointsTests(PostgresTestContainerFixture postgres) : IntegrationTestBase(postgres)
{
    [Fact]
    public async Task GetTenders_ReturnsPagedResult()
    {
        var res = await Client.GetAsync("/api/tenders?pageNumber=1&pageSize=2&sortBy=Date&sortOrder=Desc");
        res.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var body = await res.Content.ReadFromJsonAsync<PagedResult<TenderResponseDto>>();
        body.Should().NotBeNull();
        body!.Items.Should().HaveCount(2);
        body.TotalItems.Should().Be(3);
        body.PageNumber.Should().Be(1);
        body.PageSize.Should().Be(2);
    }

    [Fact]
    public async Task GetTenderById_ReturnsTender()
    {
        var res = await Client.GetAsync("/api/tenders/1001");
        res.StatusCode.Should().Be(HttpStatusCode.OK);

        var tender = await res.Content.ReadFromJsonAsync<TenderResponseDto>();
        tender.Should().NotBeNull();
        tender!.Id.Should().Be(1001);
        tender.Suppliers.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetTenders_FilterByMinEur_Works()
    {
        var res = await Client.GetAsync("/api/tenders?minPriceEur=300&pageNumber=1&pageSize=10&sortBy=PriceEur&sortOrder=Asc");
        res.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await res.Content.ReadFromJsonAsync<PagedResult<TenderResponseDto>>();
        body!.Items.Should().OnlyContain(x => x.AmountEur >= 300m);
    }
    
    [Fact]
    public async Task GetTenders_SortByPriceAsc_IsOrdered()
    {
        var res = await Client.GetAsync("/api/tenders?pageNumber=1&pageSize=10&sortBy=PriceEur&sortOrder=Asc");
        res.EnsureSuccessStatusCode();

        var body = await res.Content.ReadFromJsonAsync<PagedResult<TenderResponseDto>>();
        body!.Items.Should().BeInAscendingOrder(x => x.AmountEur);
    }
    
    [Fact]
    public async Task GetTenders_FilterByDateRange_Works()
    {
        var res = await Client.GetAsync("/api/tenders?dateFrom=2023-01-01&dateTo=2023-12-31&pageNumber=1&pageSize=10");
        res.EnsureSuccessStatusCode();

        var body = await res.Content.ReadFromJsonAsync<PagedResult<TenderResponseDto>>();
        body!.Items.Should().OnlyContain(x => x.Date >= new DateTime(2023,1,1) && x.Date <= new DateTime(2023,12,31));
    }
    
    [Fact]
    public async Task GetTenders_InvalidPageSize_Returns400()
    {
        var res = await Client.GetAsync("/api/tenders?pageNumber=1&pageSize=1000");
        res.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
    
    [Fact]
    public async Task GetTenders_SortByDateDesc_IsOrdered()
    {
        var res = await Client.GetAsync("/api/tenders?pageNumber=1&pageSize=10&sortBy=Date&sortOrder=Desc");
        res.EnsureSuccessStatusCode();

        var body = await res.Content.ReadFromJsonAsync<PagedResult<TenderResponseDto>>();
        body!.Items.Should().BeInDescendingOrder(x => x.Date);
    }
    
    [Fact]
    public async Task GetTenders_FilterByPriceRange_Works()
    {
        var res = await Client.GetAsync("/api/tenders?minPriceEur=50&maxPriceEur=300&pageNumber=1&pageSize=10");
        res.EnsureSuccessStatusCode();

        var body = await res.Content.ReadFromJsonAsync<PagedResult<TenderResponseDto>>();
        body!.Items.Should().OnlyContain(x => x.AmountEur >= 50m && x.AmountEur <= 300m);
    }

    [Fact]
    public async Task GetTenders_InvalidPriceRange_Returns400()
    {
        var res = await Client.GetAsync("/api/tenders?minPriceEur=300&maxPriceEur=50&pageNumber=1&pageSize=10");
        res.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
    
    [Fact]
    public async Task GetTenderById_NotFound_WhenMissing()
    {
        var res = await Client.GetAsync("/api/tenders/99999999");
        res.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}