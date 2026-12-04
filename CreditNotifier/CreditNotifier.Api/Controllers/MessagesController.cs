using CreditNotifier.Api.Mapping;
using CreditNotifier.Api.Models;
using CreditNotifier.Application.Interfaces;
using CreditNotifier.Application.Models;
using CreditNotifier.Application.Validation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;

namespace CreditNotifier.Api.Controllers
{
    [ApiController]
    [Route("messages")]
    public class MessagesController(
        ICreditNotificationService service,
        SendMessageValidator sendValidator,
        CreditNumberValidator creditNumberValidator,
        PageQueryValidator pageValidator) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<MessageHistoryView>> Send(SendMessage message, CancellationToken cancellationToken)
        {
            var validation = await sendValidator.ValidateAsync(message, cancellationToken);
            if (!validation.IsValid)
                return Invalid(validation);

            var history = MessageHistoryMapper.ToView(
                await service.SendAsync(message.CreditNumber, message.Template, message.Language, cancellationToken));
            if (history.Error is null)
                return Ok(history);

            if (history.Status == SendResult.TimeoutStatus)
                return StatusCode(StatusCodes.Status504GatewayTimeout, history);

            return StatusCode(StatusCodes.Status502BadGateway, history);
        }

        [HttpGet]
        public async Task<ActionResult<ICollection<MessageHistoryView>>> Get(
            string creditNumber,
            int? templateId,
            [FromQuery] PageQuery query,
            CancellationToken cancellationToken)
        {
            var creditNumberValidation = await creditNumberValidator.ValidateAsync(creditNumber, cancellationToken);
            if (!creditNumberValidation.IsValid)
                return Invalid(creditNumberValidation);

            var pageValidation = await pageValidator.ValidateAsync(query, cancellationToken);
            if (!pageValidation.IsValid)
                return Invalid(pageValidation);

            var history = await service.GetHistoryAsync(creditNumber, templateId, query, cancellationToken);
            return Ok(MessageHistoryMapper.ToView(history));
        }

        private ActionResult Invalid(ValidationResult result)
        {
            return ValidationProblem(new ValidationProblemDetails(result.ToDictionary()));
        }
    }
}
