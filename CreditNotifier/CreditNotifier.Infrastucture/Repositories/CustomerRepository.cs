using CreditNotifier.Application.Interfaces;
using CreditNotifier.Domain.Entities;
using CreditNotifier.Infrastucture.Data;
using Microsoft.EntityFrameworkCore;

namespace CreditNotifier.Infrastucture.Repositories
{
    public class CustomerRepository(CreditNotifierDbContext db) : ICustomerRepository
    {
        public Task<Customer?> GetByCreditNumberAsync(
            string creditNumber,
            CancellationToken cancellationToken)
        {
            return db.Customers.FirstOrDefaultAsync(customer =>
                customer.CreditNumber == creditNumber, cancellationToken);
        }
    }
}
