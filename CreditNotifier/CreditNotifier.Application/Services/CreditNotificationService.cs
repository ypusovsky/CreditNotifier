using CreditNotifier.Application.Exceptions;
using CreditNotifier.Application.Interfaces;
using CreditNotifier.Application.Models;
using CreditNotifier.Domain.Entities;
using CreditNotifier.Domain.Enums;
using CreditNotifier.Domain.Rendering;
using System.Globalization;

namespace CreditNotifier.Application.Services
{
    public class CreditNotificationService(
        ICustomerRepository customerRepository,
        IMessageTemplateRepository templateRepository,
        IMessageHistoryRepository historyRepository,
        IMessageSender sender) : ICreditNotificationService
    {
        public async Task<MessageHistory> SendAsync(
            string creditNumber,
            TemplateType template,
            TemplateLanguage language,
            CancellationToken cancellationToken)
        {
            var customer = await customerRepository.GetByCreditNumberAsync(creditNumber, cancellationToken)
                ?? throw new CustomerNotFoundException(creditNumber);
            var messageTemplate = await templateRepository.GetAsync(template, language, cancellationToken)
                ?? throw new TemplateNotFoundException(template, language);
            var values = new Dictionary<string, string>
            {
                ["Creditnumber"] = customer.CreditNumber,
                ["Name"] = customer.Name,
                ["Amount"] = customer.Amount.ToString(CultureInfo.InvariantCulture),
                ["DueDate"] = customer.DueDate.ToString("yyyy-MM-dd")
            };

            var body = TemplateRenderer.Render(messageTemplate.Body, values);
            var result = await sender.SendAsync(customer.PhoneNumber, body, cancellationToken);

            var messageHistory = new MessageHistory
            {
                CustomerId = customer.Id,
                MessageTemplateId = messageTemplate.Id,
                RequestedAt = DateTime.UtcNow,
                Body = body,
                ProviderMessageId = result.ProviderMessageId,
                Status = result.Status,
                StatusReason = result.StatusReason,
                Error = result.Succeeded ? null : result.Error
            };

            await historyRepository.Add(messageHistory, cancellationToken);
            return messageHistory;
        }

        public async Task<ICollection<MessageHistory>> GetHistoryAsync(
            string creditNumber,
            int? templateId,
            PageQuery page,
            CancellationToken cancellationToken)
        {
            var customer = await customerRepository.GetByCreditNumberAsync(creditNumber, cancellationToken);
            if (customer is null)
                throw new CustomerNotFoundException(creditNumber);

            return await historyRepository.GetByCreditNumberAsync(
                creditNumber,
                templateId,
                page,
                cancellationToken);
        }
    }
}
