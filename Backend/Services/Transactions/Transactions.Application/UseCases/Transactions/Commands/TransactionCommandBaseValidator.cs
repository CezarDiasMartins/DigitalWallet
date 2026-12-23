using FluentValidation;

namespace Transactions.Application.UseCases.Transactions.Commands;

public abstract class TransactionCommandBaseValidator<TCommand> : AbstractValidator<TCommand> where TCommand : TransactionCommandBase
{
    protected TransactionCommandBaseValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Value)
            .GreaterThan(0)
            .PrecisionScale(18, 2, true);

        RuleFor(x => x.CategoryId)
            .GreaterThan(0);
    }
}