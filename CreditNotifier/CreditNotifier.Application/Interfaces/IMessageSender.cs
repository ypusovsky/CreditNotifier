namespace CreditNotifier.Application.Interfaces
{
    public interface IMessageSender
    {
        Task<SendResult> SendAsync(
            string phoneNumber,
            string body,
            CancellationToken cancellationToken);
    }
}
