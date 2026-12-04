using FluentValidation;

namespace CreditNotifier.Application.Validation
{
    public class CreditNumberValidator : AbstractValidator<string>
    {
        public CreditNumberValidator()
        {
            RuleFor(creditNumber => creditNumber).ValidCreditNumber().OverridePropertyName("creditNumber");
        }
    }
}
