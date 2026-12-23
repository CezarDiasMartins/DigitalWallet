using Transactions.Application.Responses;
using Transactions.Application.UseCases.Transactions.Commands.Create;
using Transactions.Application.UseCases.Transactions.Commands.Delete;
using Transactions.Application.UseCases.Transactions.Commands.Update;
using Transactions.Application.UseCases.Transactions.Queries.Get;
using Transactions.Application.UseCases.Transactions.Queries.GetAll;
using Transactions.Application.UseCases.Transactions.Queries.List;
using Transactions.Application.UseCases.Transactions.Queries.ExistsByCategory;
using Transactions.Application.UseCases.Transactions.Queries.GetSaldo;
using Transactions.Application.UseCases.Transactions.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Transactions.API.Controllers;

[ApiController]
[Route("api/transaction")]
public sealed class TransactionController(ISender sender) : ControllerBase
{
    [HttpPost("list")]
    public async Task<ActionResult<GenericListPagedResponse<TransactionResponse>>> List([FromBody] ListTransactionsQuery query, CancellationToken cancellationToken)
    {
        var response = await sender.Send(query, cancellationToken);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<GenericDataResponse<IEnumerable<TransactionResponse>>>> GetAll(CancellationToken cancellationToken)
    {
        var response = await sender.Send(new GetTransactionsQuery(), cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GenericDataResponse<TransactionResponse>>> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await sender.Send(new GetTransactionByIdQuery { Id = id }, cancellationToken);
        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<GenericNoDataResponse>> Create([FromBody] CreateTransactionCommand command, CancellationToken cancellationToken)
    {
        var response = await sender.Send(command, cancellationToken);
        return Ok(response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<GenericNoDataResponse>> Update([FromRoute] int id, [FromBody] UpdateTransactionCommand command, CancellationToken cancellationToken)
    {
        command.Id = id;
        var response = await sender.Send(command, cancellationToken);
        return Ok(response);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<GenericNoDataResponse>> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        var response = await sender.Send(new DeleteTransactionCommand { Id = id }, cancellationToken);
        return Ok(response);
    }

    [HttpGet("/internal/transactions/category/{categoryId:int}/exists")]
    public async Task<ActionResult<bool>> ExistsByCategory([FromRoute] int categoryId, CancellationToken cancellationToken)
    {
        return Ok(await sender.Send(new ExistsByCategoryQuery(categoryId), cancellationToken));
    }

    [HttpGet("saldo")]
    public async Task<ActionResult<decimal>> GetSaldo(CancellationToken cancellationToken)
    {
        return Ok(await sender.Send(new GetSaldoQuery(), cancellationToken));
    }
}