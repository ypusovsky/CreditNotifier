using CreditNotifier.Application.Interfaces;
using CreditNotifier.Infrastucture.MessageBird.Responses;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;

namespace CreditNotifier.Infrastucture.MessageBird
{
    public class MessageBirdSmsSender(HttpClient httpClient, IOptions<MessageBirdOptions> options) : IMessageSender
    {
        public async Task<SendResult> SendAsync(string phoneNumber, string body, CancellationToken cancellationToken)
        {
            var messageBird = options.Value;
            using var request = new HttpRequestMessage(HttpMethod.Post, "messages");
            request.Headers.TryAddWithoutValidation("Authorization", "AccessKey " + messageBird.AccessKey);
            request.Content = JsonContent.Create(new
            {
                originator = messageBird.Originator,
                recipients = new[] { phoneNumber },
                body
            });

            try
            {
                using var response = await httpClient.SendAsync(request, cancellationToken);
                return await MessageBirdResponse.Read(response, cancellationToken);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                return MessageBirdResponse.Failed(SendResult.TimeoutStatus, "MessageBird timed out.");
            }
            catch (HttpRequestException exception)
            {
                return MessageBirdResponse.Failed(SendResult.NetworkStatus, exception.Message);
            }
        }
    }
}
