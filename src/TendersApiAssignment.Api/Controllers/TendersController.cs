using Microsoft.AspNetCore.Mvc;
using TendersApiAssignment.Application.Common;
using TendersApiAssignment.Application.DTOs;
using TendersApiAssignment.Application.Interfaces;

namespace TendersApiAssignment.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TendersController(ITenderReadService readService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<TenderResponseDto>>> GetTenders([FromQuery] TenderListQueryParameters parameters)
    {
        return Ok(await readService.GetTendersAsync(parameters));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TenderResponseDto>> GetTenderById(int id)
    {
        var tender = await readService.GetTenderByIdAsync(id);
        
        if (tender == null) 
            return NotFound();
        
        return Ok(tender);
    }
}