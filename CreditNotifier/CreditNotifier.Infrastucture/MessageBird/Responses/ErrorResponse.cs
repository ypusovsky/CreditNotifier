using CreditNotifier.Infrastucture.MessageBird.Models;
using System.Text.Json;

namespace CreditNotifier.Infrastucture.MessageBird.Responses
{
    public class ErrorResponse
    {
        public List<ApiError>? Errors { get; set; }

        public static string ReadDescription(string payload, JsonSerializerOptions jsonOptions)
        {
            try
            {
                var error = JsonSerializer.Deserialize<ErrorResponse>(payload, jsonOptions);
                var description = error?.Errors?.FirstOrDefault()?.Description;
                if (!string.IsNullOrWhiteSpace(description))
                    return description;
            }
            catch (JsonException)
            {
            }

            if (string.IsNullOrWhiteSpace(payload) || payload.Contains("<html", StringComparison.OrdinalIgnoreCase))
                return "MessageBird rejected the message.";

            return payload;
        }
    }
}
