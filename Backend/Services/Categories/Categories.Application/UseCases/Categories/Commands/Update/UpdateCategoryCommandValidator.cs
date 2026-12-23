using FluentValidation;

namespace Categories.Application.UseCases.Categories.Commands.Update;

public sealed class UpdateCategoryCommandValidator : CategoryCommandBaseValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);
    }
}