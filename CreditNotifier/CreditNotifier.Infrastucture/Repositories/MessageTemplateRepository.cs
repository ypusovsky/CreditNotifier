using CreditNotifier.Application.Interfaces;
using CreditNotifier.Domain.Entities;
using CreditNotifier.Domain.Enums;
using CreditNotifier.Infrastucture.Data;
using Microsoft.EntityFrameworkCore;

namespace CreditNotifier.Infrastucture.Repositories
{
    public class MessageTemplateRepository(CreditNotifierDbContext db) : IMessageTemplateRepository
    {
        public Task<MessageTemplate?> GetAsync(
            TemplateType type,
            TemplateLanguage language,
            CancellationToken cancellationToken)
        {
            return db.MessageTemplates.FirstOrDefaultAsync(
                template => template.Type == type && template.Language == language,
                cancellationToken);
        }
    }
}
