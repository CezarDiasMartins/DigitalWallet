using FluentValidation;

namespace Categories.Application.UseCases.Categories.Commands;

public abstract class CategoryCommandBaseValidator<TCommand> : AbstractValidator<TCommand> where TCommand : CategoryCommandBase
{
    protected CategoryCommandBaseValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Type)
            .Must(type => type is "E" or "S")
            .WithMessage("O tipo deve ser E (entrada) ou S (saída).");
    }
}
