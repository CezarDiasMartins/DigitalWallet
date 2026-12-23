using FluentValidation;

namespace Categories.Application.UseCases.Categories.Queries.CategoryExists;

public sealed class CategoryExistsQueryValidator : AbstractValidator<CategoryExistsQuery>
{
    public CategoryExistsQueryValidator()
    {
        RuleFor(x => x.CategoryId).GreaterThan(0);
    }
}