using TendersApiAssignment.Application.Common;
using TendersApiAssignment.Application.DTOs;

namespace TendersApiAssignment.Application.Interfaces;

public interface ITenderReadService
{
    Task<PagedResult<TenderResponseDto>> GetTendersAsync(TenderListQueryParameters listQuery);
    Task<TenderResponseDto> GetTenderByIdAsync(int externalId);
}