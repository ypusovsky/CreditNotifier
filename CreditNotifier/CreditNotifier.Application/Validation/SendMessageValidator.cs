using CreditNotifier.Application.Models;
using FluentValidation;

namespace CreditNotifier.Application.Validation
{
    public class SendMessageValidator : AbstractValidator<SendMessage>
    {
        public SendMessageValidator()
        {
            RuleFor(message => message.CreditNumber).ValidCreditNumber().OverridePropertyName("creditNumber");
            RuleFor(message => message.Template).IsInEnum().OverridePropertyName("template")
                .WithMessage("template must be Reminder, Dunning or Termination.");
            RuleFor(message => message.Language).IsInEnum().OverridePropertyName("language")
                .WithMessage("language must be En, De or It.");
        }
    }
}
