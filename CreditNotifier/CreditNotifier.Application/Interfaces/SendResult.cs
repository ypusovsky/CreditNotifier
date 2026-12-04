namespace CreditNotifier.Application.Interfaces
{
    public class SendResult
    {
        public const string TimeoutStatus = "timeout";
        public const string NetworkStatus = "network";

        public bool Succeeded { get; set; }
        public string? ProviderMessageId { get; set; }
        public string? Status { get; set; }
        public string? StatusReason { get; set; }
        public string? Error { get; set; }
    }
}
