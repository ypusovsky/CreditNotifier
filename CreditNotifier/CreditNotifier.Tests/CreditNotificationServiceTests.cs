using CreditNotifier.Application.Exceptions;
using CreditNotifier.Application.Interfaces;
using CreditNotifier.Application.Models;
using CreditNotifier.Application.Services;
using CreditNotifier.Domain.Entities;
using CreditNotifier.Domain.Enums;

namespace CreditNotifier.Tests
{
    public class CreditNotificationServiceTests
    {
        [Fact]
        public async Task Send_throws_when_customer_is_missing()
        {
            var customerRepository = new CustomerRepository();
            var sender = new Sender();
            var historyRepository = new HistoryRepository();
            var service = Service(customerRepository, new TemplateRepository(), historyRepository, sender);

            await Assert.ThrowsAsync<CustomerNotFoundException>(() =>
                service.SendAsync("VC-404", TemplateType.Reminder, TemplateLanguage.En, CancellationToken.None));

            Assert.Equal(0, sender.Calls);
            Assert.Empty(historyRepository.Added);
        }

        [Fact]
        public async Task Send_throws_when_template_is_missing()
        {
            var customerRepository = new CustomerRepository { Customer = Anna() };
            var sender = new Sender();
            var historyRepository = new HistoryRepository();
            var service = Service(customerRepository, new TemplateRepository(), historyRepository, sender);

            await Assert.ThrowsAsync<TemplateNotFoundException>(() =>
                service.SendAsync("VC-1001", TemplateType.Reminder, TemplateLanguage.De, CancellationToken.None));

            Assert.Equal(0, sender.Calls);
            Assert.Empty(historyRepository.Added);
        }

        [Fact]
        public async Task Send_stores_one_row_when_provider_accepts()
        {
            var historyRepository = new HistoryRepository();
            var sender = new Sender
            {
                Result = new SendResult
                {
                    Succeeded = true,
                    ProviderMessageId = "mb-1",
                    Status = "sent",
                    StatusReason = "ok"
                }
            };
            var service = Service(new CustomerRepository { Customer = Anna() }, new TemplateRepository { Template = Reminder() }, historyRepository, sender);

            var messageHistory = await service.SendAsync("VC-1001", TemplateType.Reminder, TemplateLanguage.En, CancellationToken.None);

            Assert.Equal(messageHistory, Assert.Single(historyRepository.Added));
            Assert.Equal("Dear Anna, pay 250.50 by 2026-12-03. Ref VC-1001.", messageHistory.Body);
            Assert.Equal("mb-1", messageHistory.ProviderMessageId);
            Assert.Null(messageHistory.Error);
            Assert.Equal(1, sender.Calls);
        }

        [Fact]
        public async Task Send_stores_one_row_when_provider_rejects()
        {
            var historyRepository = new HistoryRepository();
            var sender = new Sender
            {
                Result = new SendResult
                {
                    Succeeded = false,
                    Status = "failed",
                    Error = "invalid recipient"
                }
            };
            var service = Service(new CustomerRepository { Customer = Anna() }, new TemplateRepository { Template = Reminder() }, historyRepository, sender);

            var messageHistory = await service.SendAsync("VC-1001", TemplateType.Reminder, TemplateLanguage.En, CancellationToken.None);

            Assert.Equal(messageHistory, Assert.Single(historyRepository.Added));
            Assert.Equal("invalid recipient", messageHistory.Error);
            Assert.Equal(1, sender.Calls);
        }

        [Fact]
        public async Task GetHistory_throws_when_customer_is_missing()
        {
            var historyRepository = new HistoryRepository();
            var service = Service(new CustomerRepository(), new TemplateRepository(), historyRepository, new Sender());

            await Assert.ThrowsAsync<CustomerNotFoundException>(() =>
                service.GetHistoryAsync("VC-404", null, new PageQuery(), CancellationToken.None));

            Assert.Null(historyRepository.Page);
        }

        [Fact]
        public async Task GetHistory_passes_the_page_through()
        {
            var page = new PageQuery { Page = 2, PageSize = 10 };
            var rows = new List<MessageHistory> { new() { Id = 5 } };
            var historyRepository = new HistoryRepository { Rows = rows };
            var service = Service(new CustomerRepository { Customer = Anna() }, new TemplateRepository(), historyRepository, new Sender());

            var result = await service.GetHistoryAsync("VC-1001", 3, page, CancellationToken.None);

            Assert.Equal(rows, result);
            Assert.Equal("VC-1001", historyRepository.CreditNumber);
            Assert.Equal(3, historyRepository.TemplateId);
            Assert.Equal(page, historyRepository.Page);
        }

        private static CreditNotificationService Service(
            CustomerRepository customerRepository,
            TemplateRepository templateRepository,
            HistoryRepository historyRepository,
            Sender sender)
        {
            return new CreditNotificationService(customerRepository, templateRepository, historyRepository, sender);
        }

        private static Customer Anna()
        {
            return new Customer
            {
                Id = 7,
                PhoneNumber = "+491511234567",
                CreditNumber = "VC-1001",
                Name = "Anna",
                Amount = 250.50m,
                DueDate = new DateTime(2026, 12, 3)
            };
        }

        private static MessageTemplate Reminder()
        {
            return new MessageTemplate
            {
                Id = 3,
                Type = TemplateType.Reminder,
                Language = TemplateLanguage.En,
                Body = "Dear {Name}, pay {Amount} by {DueDate}. Ref {Creditnumber}."
            };
        }

        private class CustomerRepository : ICustomerRepository
        {
            public Customer? Customer { get; set; }

            public Task<Customer?> GetByCreditNumberAsync(string creditNumber, CancellationToken cancellationToken)
            {
                return Task.FromResult(Customer);
            }
        }

        private class TemplateRepository : IMessageTemplateRepository
        {
            public MessageTemplate? Template { get; set; }

            public Task<MessageTemplate?> GetAsync(TemplateType type, TemplateLanguage language, CancellationToken cancellationToken)
            {
                return Task.FromResult(Template);
            }
        }

        private class HistoryRepository : IMessageHistoryRepository
        {
            public List<MessageHistory> Added { get; } = new();
            public ICollection<MessageHistory> Rows { get; set; } = new List<MessageHistory>();
            public string? CreditNumber { get; private set; }
            public int? TemplateId { get; private set; }
            public PageQuery? Page { get; private set; }

            public Task Add(MessageHistory messageHistory, CancellationToken cancellation)
            {
                Added.Add(messageHistory);
                return Task.CompletedTask;
            }

            public Task<ICollection<MessageHistory>> GetByCreditNumberAsync(
                string creditNumber,
                int? templateId,
                PageQuery page,
                CancellationToken cancellationToken)
            {
                CreditNumber = creditNumber;
                TemplateId = templateId;
                Page = page;
                return Task.FromResult(Rows);
            }
        }

        private class Sender : IMessageSender
        {
            public SendResult Result { get; set; } = new();
            public int Calls { get; private set; }

            public Task<SendResult> SendAsync(string phoneNumber, string body, CancellationToken cancellationToken)
            {
                Calls++;
                return Task.FromResult(Result);
            }
        }
    }
}
