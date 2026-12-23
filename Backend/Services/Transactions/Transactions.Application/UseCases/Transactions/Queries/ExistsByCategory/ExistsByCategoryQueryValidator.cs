using FluentValidation;

namespace Transactions.Application.UseCases.Transactions.Queries.ExistsByCategory;

public sealed class ExistsByCategoryQueryValidator : AbstractValidator<ExistsByCategoryQuery>
{
    public ExistsByCategoryQueryValidator()
    {
        RuleFor(x => x.CategoryId).GreaterThan(0);
    }
}