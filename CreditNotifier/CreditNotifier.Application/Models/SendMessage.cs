using CreditNotifier.Domain.Enums;

namespace CreditNotifier.Application.Models
{
    public class SendMessage
    {
        public string CreditNumber { get; set; } = "";
        public TemplateType Template { get; set; }
        public TemplateLanguage Language { get; set; }
    }
}
