using CreditNotifier.Application.Interfaces;
using CreditNotifier.Application.Models;
using CreditNotifier.Domain.Entities;
using CreditNotifier.Infrastucture.Data;
using Microsoft.EntityFrameworkCore;

namespace CreditNotifier.Infrastucture.Repositories
{
    public class MessageHistoryRepository(CreditNotifierDbContext db) : IMessageHistoryRepository
    {
        public async Task Add(
            MessageHistory messageHistory,
            CancellationToken cancellation)
        {
            db.MessageHistories.Add(messageHistory);
            await db.SaveChangesAsync(cancellation);
        }

        public async Task<ICollection<MessageHistory>> GetByCreditNumberAsync(
            string creditNumber,
            int? templateId,
            PageQuery page,
            CancellationToken cancellationToken)
        {
            var query = db.MessageHistories.AsNoTracking().Where(history =>
                db.Customers.Any(customer =>
                    customer.Id == history.CustomerId &&
                    customer.CreditNumber == creditNumber));

            if (templateId is not null)
                query = query.Where(history => history.MessageTemplateId == templateId);

            if (page.From is not null)
                query = query.Where(history => history.RequestedAt >= page.From);

            if (page.To is not null)
                query = query.Where(history => history.RequestedAt <= page.To);

            return await query
                .OrderByDescending(history => history.RequestedAt)
                .Skip((page.Page - 1) * page.PageSize)
                .Take(page.PageSize)
                .ToListAsync(cancellationToken);
        }
    }
}
