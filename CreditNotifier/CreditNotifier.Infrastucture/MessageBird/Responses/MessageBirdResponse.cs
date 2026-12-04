using CreditNotifier.Application.Interfaces;
using System.Text.Json;

namespace CreditNotifier.Infrastucture.MessageBird.Responses
{
    public static class MessageBirdResponse
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public static async Task<SendResult> Read(HttpResponseMessage response, CancellationToken cancellationToken)
        {
            var payload = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
                return Failed(((int)response.StatusCode).ToString(), ErrorResponse.ReadDescription(payload, JsonOptions));

            return MessageResponse.Read(payload, JsonOptions);
        }

        public static SendResult Failed(string status, string error)
        {
            return new SendResult
            {
                Succeeded = false,
                Status = status,
                Error = error
            };
        }
    }
}
