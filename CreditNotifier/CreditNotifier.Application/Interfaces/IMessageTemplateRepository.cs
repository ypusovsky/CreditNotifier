using CreditNotifier.Domain.Entities;
using CreditNotifier.Domain.Enums;

namespace CreditNotifier.Application.Interfaces
{
    public interface IMessageTemplateRepository
    {
        Task<MessageTemplate?> GetAsync(
            TemplateType type,
            TemplateLanguage language,
            CancellationToken cancellationToken);
    }
}
