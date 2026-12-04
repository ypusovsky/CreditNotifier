using CreditNotifier.Application.Models;
using CreditNotifier.Domain.Entities;
using CreditNotifier.Domain.Enums;

namespace CreditNotifier.Application.Interfaces
{
    public interface ICreditNotificationService
    {
        Task<MessageHistory> SendAsync(
            string creditNumber,
            TemplateType template,
            TemplateLanguage language,
            CancellationToken cancellationToken);

        Task<ICollection<MessageHistory>> GetHistoryAsync(
            string creditNumber,
            int? templateId,
            PageQuery page,
            CancellationToken cancellationToken);
    }
}
