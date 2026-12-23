using FluentValidation;

namespace Categories.Application.UseCases.Categories.Commands;

public abstract class CategoryCommandBaseValidator<TCommand> : AbstractValidator<TCommand> where TCommand : CategoryCommandBase
{
    protected CategoryCommandBaseValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);
    }
}