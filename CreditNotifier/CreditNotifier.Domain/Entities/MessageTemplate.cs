using CreditNotifier.Domain.Enums;

namespace CreditNotifier.Domain.Entities
{
    public class MessageTemplate
    {
        public int Id { get; set; }
        public TemplateType Type { get; set; }
        public TemplateLanguage Language { get; set; }
        public string Body { get; set; } = string.Empty;
    }
}
