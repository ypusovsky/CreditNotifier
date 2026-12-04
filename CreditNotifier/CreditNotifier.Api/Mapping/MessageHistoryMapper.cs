using CreditNotifier.Api.Models;
using CreditNotifier.Domain.Entities;

namespace CreditNotifier.Api.Mapping
{
    public static class MessageHistoryMapper
    {
        public static MessageHistoryView ToView(MessageHistory history)
        {
            return new MessageHistoryView
            {
                Id = history.Id,
                MessageTemplateId = history.MessageTemplateId,
                RequestedAt = history.RequestedAt,
                Body = history.Body,
                ProviderMessageId = history.ProviderMessageId,
                Status = history.Status,
                StatusReason = history.StatusReason,
                Error = history.Error
            };
        }

        public static List<MessageHistoryView> ToView(IEnumerable<MessageHistory> history)
        {
            return history.Select(ToView).ToList();
        }
    }
}
