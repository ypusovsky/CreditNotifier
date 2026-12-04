using FluentValidation;

namespace CreditNotifier.Application.Validation
{
    public static class CreditNumberRules
    {
        public static IRuleBuilderOptions<T, string> ValidCreditNumber<T>(this IRuleBuilder<T, string> rule)
        {
            return rule
                .NotEmpty().WithMessage("creditNumber is required.")
                .MaximumLength(32).WithMessage("creditNumber must be at most 32 characters.")
                .Matches("^[A-Za-z0-9-]+$").WithMessage("creditNumber may contain only letters, digits and a hyphen.");
        }
    }
}
