using System.Net;
using Documents.API.Receipts;
using FluentValidation;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Documents.API.Controllers;

[ApiController]
[Route("api/document")]
public sealed class DocumentController(ISender sender, IValidator<RequestReceiptCommand> validator) : ControllerBase
{
    [HttpGet("{transactionId:int}/download")]
    public async Task<IActionResult> Download(int transactionId, CancellationToken cancellationToken)
    {
        var command = new RequestReceiptCommand(transactionId);
        var validation = await validator.ValidateAsync(command, cancellationToken);
        
        if (!validation.IsValid)
            return BadRequest(new { errors = validation.Errors.Select(x => x.ErrorMessage) });

        try
        {
            var pdf = await sender.Send(command, cancellationToken);
            return File(pdf, "application/pdf", $"comprovante-{transactionId}.pdf");
        }
        catch (HttpRequestException exception) when (exception.StatusCode == HttpStatusCode.NotFound)
        {
            return NotFound(new { errors = new[] { "Transação ou categoria não encontrada." } });
        }
        catch (RequestTimeoutException)
        {
            return Problem("Tempo de geração do comprovante esgotado.", statusCode: StatusCodes.Status504GatewayTimeout);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested && exception is HttpRequestException or OperationCanceledException or System.Text.Json.JsonException or MassTransitException)
        {
            return Problem("Serviço de comprovantes indisponível.", statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }
}