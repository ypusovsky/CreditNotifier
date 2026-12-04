using CreditNotifier.Domain.Entities;

namespace CreditNotifier.Application.Interfaces
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByCreditNumberAsync(
            string creditNumber,
            CancellationToken cancellationToken);
    }
}
