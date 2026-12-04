using CreditNotifier.Domain.Enums;

namespace CreditNotifier.Application.Exceptions
{
    public class TemplateNotFoundException(
        TemplateType type,
        TemplateLanguage language) :
            Exception($"Template {type} for {language} was not found.")
    {
    }
}
