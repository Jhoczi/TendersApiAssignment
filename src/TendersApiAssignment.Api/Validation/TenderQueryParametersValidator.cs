using FluentValidation;
using TendersApiAssignment.Application.DTOs;

namespace TendersApiAssignment.Api.Validation;

public class TenderQueryParametersValidator : AbstractValidator<TenderListQueryParameters>
{
    public TenderQueryParametersValidator()
    {
        RuleFor(x => x.TenderId)
            .GreaterThan(0);
        
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(x => x)
            .Must(x => !x.MinPriceEur.HasValue || !x.MaxPriceEur.HasValue || x.MinPriceEur <= x.MaxPriceEur)
            .WithMessage("MinPriceEur must be less than or equal to MaxPriceEur.");

        RuleFor(x => x)
            .Must(x => !x.DateFrom.HasValue || !x.DateTo.HasValue || x.DateFrom <= x.DateTo)
            .WithMessage("DateFrom must be earlier than or equal to DateTo.");
    }
}