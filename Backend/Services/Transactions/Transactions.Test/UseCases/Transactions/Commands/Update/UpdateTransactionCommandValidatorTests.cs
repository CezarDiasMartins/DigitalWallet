using Transactions.Application.UseCases.Transactions.Commands.Update;

namespace Transactions.Test.UseCases.Transactions.Commands.Update;

public class UpdateTransactionCommandValidatorTests
{
    [Test]
    public void ValidateAcceptsValidRequest()
    {
        var validator = new UpdateTransactionCommandValidator();
        var request = new UpdateTransactionCommand { Id = 1, Title = " Atualizada ", Value = 50, CategoryId = 2 };

        Assert.That(validator.Validate(request).IsValid, Is.True);
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void ValidateRejectsInvalidId(int id)
    {
        var validator = new UpdateTransactionCommandValidator();
        var request = new UpdateTransactionCommand { Title = " Atualizada ", Value = 50, CategoryId = 2, Id = id };

        Assert.That(validator.Validate(request).Errors.Any(x => x.PropertyName == "Id"), Is.True);
    }
}