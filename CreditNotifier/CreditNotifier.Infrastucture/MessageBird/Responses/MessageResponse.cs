using CreditNotifier.Application.Interfaces;
using CreditNotifier.Infrastucture.MessageBird.Models;
using System.Text.Json;

namespace CreditNotifier.Infrastucture.MessageBird.Responses
{
    public class MessageResponse
    {
        public string? Id { get; set; }
        public RecipientList? Recipients { get; set; }

        public static SendResult Read(string payload, JsonSerializerOptions jsonOptions)
        {
            var message = JsonSerializer.Deserialize<MessageResponse>(payload, jsonOptions);
            var item = message?.Recipients?.Items?.FirstOrDefault();
            return new SendResult
            {
                Succeeded = true,
                ProviderMessageId = message?.Id,
                Status = item?.Status,
                StatusReason = item?.StatusReason
            };
        }
    }
}
