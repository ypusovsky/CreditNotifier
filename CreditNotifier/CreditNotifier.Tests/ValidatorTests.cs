using CreditNotifier.Application.Models;
using CreditNotifier.Application.Validation;
using CreditNotifier.Domain.Enums;

namespace CreditNotifier.Tests
{
    public class ValidatorTests
    {
        private readonly SendMessageValidator sendValidator = new();
        private readonly PageQueryValidator pageValidator = new();

        [Fact]
        public void Send_accepts_a_credit_number()
        {
            var result = sendValidator.Validate(new SendMessage
            {
                CreditNumber = "VC-1001",
                Template = TemplateType.Reminder,
                Language = TemplateLanguage.En
            });

            Assert.True(result.IsValid);
        }

        [Fact]
        public void Send_rejects_a_credit_number_with_a_space()
        {
            var result = sendValidator.Validate(new SendMessage
            {
                CreditNumber = "VC 1001",
                Template = TemplateType.Reminder,
                Language = TemplateLanguage.En
            });

            Assert.False(result.IsValid);
        }

        [Fact]
        public void Send_rejects_an_unknown_template()
        {
            var result = sendValidator.Validate(new SendMessage
            {
                CreditNumber = "VC-1001",
                Template = (TemplateType)0,
                Language = TemplateLanguage.En
            });

            Assert.False(result.IsValid);
        }

        [Fact]
        public void Page_rejects_a_size_above_50()
        {
            var result = pageValidator.Validate(new PageQuery { Page = 1, PageSize = 51 });

            Assert.False(result.IsValid);
        }

        [Fact]
        public void Page_rejects_a_range_that_ends_before_it_starts()
        {
            var result = pageValidator.Validate(new PageQuery
            {
                From = new DateTime(2026, 12, 3),
                To = new DateTime(2026, 12, 1)
            });

            Assert.False(result.IsValid);
        }
    }
}
