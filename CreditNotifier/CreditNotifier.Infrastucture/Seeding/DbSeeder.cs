using CreditNotifier.Domain.Entities;
using CreditNotifier.Domain.Enums;
using CreditNotifier.Infrastucture.Data;
using Microsoft.EntityFrameworkCore;

namespace CreditNotifier.Infrastucture.Seeding
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(CreditNotifierDbContext db, CancellationToken cancellationToken)
        {
            if (await db.Customers.AnyAsync(cancellationToken))
                return;

            db.Customers.AddRange(
                new Customer
                {
                    PhoneNumber = "491511111111",
                    CreditNumber = "VC-1001",
                    Name = "Anna Berg",
                    Amount = 250.50m,
                    DueDate = new DateTime(2026, 12, 3)
                },
                new Customer
                {
                    PhoneNumber = "491522222222",
                    CreditNumber = "VC-1002",
                    Name = "Markus Klein",
                    Amount = 1200m,
                    DueDate = new DateTime(2026, 11, 15)
                },
                new Customer
                {
                    PhoneNumber = "491533333333",
                    CreditNumber = "VC-1003",
                    Name = "Lea Hoffmann",
                    Amount = 89.90m,
                    DueDate = new DateTime(2026, 10, 1)
                });

            db.MessageTemplates.AddRange(
                new MessageTemplate
                {
                    Type = TemplateType.Reminder,
                    Language = TemplateLanguage.En,
                    Body = "Dear {Name}, credit {Creditnumber} of {Amount} is due on {DueDate}."
                },
                new MessageTemplate
                {
                    Type = TemplateType.Dunning,
                    Language = TemplateLanguage.En,
                    Body = "Dear {Name}, credit {Creditnumber} of {Amount} was due on {DueDate}. Please pay."
                },
                new MessageTemplate
                {
                    Type = TemplateType.Termination,
                    Language = TemplateLanguage.En,
                    Body = "Dear {Name}, credit {Creditnumber} of {Amount} due {DueDate} is terminated."
                });

            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
