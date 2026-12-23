using Transactions.Application.UseCases.Transactions.Commands.Create;

namespace Transactions.Test.UseCases.Transactions.Commands.Create;

public class CreateTransactionCommandValidatorTests
{
    [Test]
    public void ValidateAcceptsValidRequest()
    {
        var validator = new CreateTransactionCommandValidator();
        var request = new CreateTransactionCommand { Title = " Exemplo ", Value = 25, CategoryId = 1 };

        Assert.That(validator.Validate(request).IsValid, Is.True);
    }

    [TestCase("")]
    [TestCase(" ")]
    public void ValidateRejectsEmptyTitle(string value)
    {
        var validator = new CreateTransactionCommandValidator();
        var request = new CreateTransactionCommand { Title = " Exemplo ", Value = 25, CategoryId = 1 };
        request.Title = value;

        Assert.That(validator.Validate(request).Errors.Any(x => x.PropertyName == "Title"), Is.True);
    }

    [Test]
    public void ValidateRejectsLongTitle()
    {
        var validator = new CreateTransactionCommandValidator();
        var request = new CreateTransactionCommand { Title = " Exemplo ", Value = 25, CategoryId = 1 };
        request.Title = new string('x', 151);

        Assert.That(validator.Validate(request).IsValid, Is.False);
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(1.001)]
    public void ValidateRejectsInvalidValue(double value)
    {
        var validator = new CreateTransactionCommandValidator();
        var request = new CreateTransactionCommand { Title = " Exemplo ", Value = 25, CategoryId = 1 };
        request.Value = (decimal)value;

        Assert.That(validator.Validate(request).Errors.Any(x => x.PropertyName == "Value"), Is.True);
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void ValidateRejectsInvalidCategory(int categoryId)
    {
        var validator = new CreateTransactionCommandValidator();
        var request = new CreateTransactionCommand { Title = " Exemplo ", Value = 25, CategoryId = 1 };
        request.CategoryId = categoryId;

        Assert.That(validator.Validate(request).IsValid, Is.False);
    }
}