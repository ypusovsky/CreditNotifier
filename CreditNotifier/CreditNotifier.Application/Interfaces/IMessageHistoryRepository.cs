using CreditNotifier.Application.Models;
using CreditNotifier.Domain.Entities;

namespace CreditNotifier.Application.Interfaces
{
    public interface IMessageHistoryRepository
    {
        Task Add(
            MessageHistory messageHistory,
            CancellationToken cancellation);

        Task<ICollection<MessageHistory>> GetByCreditNumberAsync(
            string creditNumber,
            int? templateId,
            PageQuery page,
            CancellationToken cancellationToken);
    }
}
