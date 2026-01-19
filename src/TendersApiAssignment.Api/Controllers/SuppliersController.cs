using Microsoft.AspNetCore.Mvc;
using TendersApiAssignment.Application.Common;
using TendersApiAssignment.Application.DTOs;
using TendersApiAssignment.Application.Extensions;
using TendersApiAssignment.Application.Interfaces;

namespace TendersApiAssignment.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SuppliersController(ITenderReadService readService) : ControllerBase
{
    [HttpGet("{supplierId:int}/won-tenders")]
    public async Task<ActionResult<PagedResult<TenderResponseDto>>> GetWonTenders(
        int supplierId,
        [FromQuery] WonTendersQueryParameters query)
    {
        var parameters = query.AsTenderListQueryParameters(supplierId);

        return Ok(await readService.GetTendersAsync(parameters));
    }
}