using CreditNotifier.Application.Models;
using FluentValidation;

namespace CreditNotifier.Application.Validation
{
    public class PageQueryValidator : AbstractValidator<PageQuery>
    {
        public PageQueryValidator()
        {
            RuleFor(page => page.Page).GreaterThanOrEqualTo(1).OverridePropertyName("page")
                .WithMessage("page must be at least 1.");
            RuleFor(page => page.PageSize).InclusiveBetween(1, 50).OverridePropertyName("pageSize")
                .WithMessage("pageSize must be from 1 to 50.");
            RuleFor(page => page)
                .Must(page => page.From <= page.To)
                .When(page => page.From != null && page.To != null)
                .OverridePropertyName("to")
                .WithMessage("to must be on or after from.");
        }
    }
}
