using FluentValidation;

namespace Transactions.Application.UseCases.Transactions.Queries.List;

public sealed class ListTransactionsQueryValidator : AbstractValidator<ListTransactionsQuery>
{
    public ListTransactionsQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.QuantityData)
            .InclusiveBetween(1, 100);

        RuleFor(x => x)
            .Must(x => (long)x.Page * x.QuantityData <= int.MaxValue)
            .When(x => x.Page >= 0 && x.QuantityData > 0)
            .WithMessage("A página solicitada ultrapassa o limite permitido.");
    }
}
