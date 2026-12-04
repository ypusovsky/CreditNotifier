namespace CreditNotifier.Domain.Entities
{
    public class MessageHistory
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int MessageTemplateId { get; set; }
        public DateTime RequestedAt { get; set; }
        public string Body { get; set; } = string.Empty;
        public string? ProviderMessageId { get; set; }
        public string? Status { get; set; }
        public string? StatusReason { get; set; }
        public string? Error { get; set; }
    }
}
