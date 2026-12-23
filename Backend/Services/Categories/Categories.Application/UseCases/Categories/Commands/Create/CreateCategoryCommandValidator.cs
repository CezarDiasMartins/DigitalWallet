using FluentValidation;

namespace Categories.Application.UseCases.Categories.Commands.Create;

public sealed class CreateCategoryCommandValidator : CategoryCommandBaseValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.Type)
            .Must(type => type is "E" or "S")
            .WithMessage("O tipo deve ser E (entrada) ou S (saída).");
    }
}