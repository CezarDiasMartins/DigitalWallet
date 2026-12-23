using FluentValidation;
using Transactions.Application.Responses;
using Transactions.Application.Services;
using Transactions.Application.UseCases.Transactions.Commands.Create;

namespace Transactions.Test.Services;

public class ValidationBehaviorTests
{
    [Test]
    public async Task HandleContinuesWhenRequestIsValid()
    {
        var behavior = new ValidationBehavior<CreateTransactionCommand, GenericNoDataResponse>([new CreateTransactionCommandValidator()]);
        var expected = new GenericNoDataResponse();

        var response = await behavior.Handle(new CreateTransactionCommand { Title = " Exemplo ", Value = 25, CategoryId = 1 }, _ => Task.FromResult(expected), CancellationToken.None);

        Assert.That(response, Is.SameAs(expected));
    }

    [Test]
    public void HandleRejectsInvalidRequestBeforeExecutingHandler()
    {
        var behavior = new ValidationBehavior<CreateTransactionCommand, GenericNoDataResponse>([new CreateTransactionCommandValidator()]);
        var executed = false;

        Assert.ThrowsAsync<ValidationException>(async () => await behavior.Handle(new CreateTransactionCommand(), _ =>
        {
            executed = true;
            return Task.FromResult(new GenericNoDataResponse());
        }, CancellationToken.None));
        Assert.That(executed, Is.False);
    }
}