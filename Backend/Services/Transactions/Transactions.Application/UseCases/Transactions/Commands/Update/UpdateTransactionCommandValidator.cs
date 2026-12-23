using FluentValidation;

namespace Transactions.Application.UseCases.Transactions.Commands.Update;

public sealed class UpdateTransactionCommandValidator : TransactionCommandBaseValidator<UpdateTransactionCommand>
{
    public UpdateTransactionCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);
    }
}