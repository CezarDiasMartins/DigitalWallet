using FluentValidation;
using Categories.Application.Responses;
using Categories.Application.Services;
using Categories.Application.UseCases.Categories.Commands.Create;

namespace Categories.Test.Services;

public class ValidationBehaviorTests
{
    [Test]
    public async Task HandleContinuesWhenRequestIsValid()
    {
        var behavior = new ValidationBehavior<CreateCategoryCommand, GenericNoDataResponse>([new CreateCategoryCommandValidator()]);
        var expected = new GenericNoDataResponse();

        var response = await behavior.Handle(new CreateCategoryCommand { Name = " Exemplo ", Type = "E" }, _ => Task.FromResult(expected), CancellationToken.None);

        Assert.That(response, Is.SameAs(expected));
    }

    [Test]
    public void HandleRejectsInvalidRequestBeforeExecutingHandler()
    {
        var behavior = new ValidationBehavior<CreateCategoryCommand, GenericNoDataResponse>([new CreateCategoryCommandValidator()]);
        var executed = false;

        Assert.ThrowsAsync<ValidationException>(async () => await behavior.Handle(new CreateCategoryCommand(), _ =>
        {
            executed = true;
            return Task.FromResult(new GenericNoDataResponse());
        }, CancellationToken.None));
        Assert.That(executed, Is.False);
    }
}