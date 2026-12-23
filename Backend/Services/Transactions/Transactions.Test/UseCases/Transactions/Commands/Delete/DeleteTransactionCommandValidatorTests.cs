using Transactions.Application.UseCases.Transactions.Commands.Delete;

namespace Transactions.Test.UseCases.Transactions.Commands.Delete;

public class DeleteTransactionCommandValidatorTests
{
    [Test]
    public void ValidateAcceptsValidRequest()
    {
        var validator = new DeleteTransactionCommandValidator();
        var request = new DeleteTransactionCommand { Id = 1 };

        Assert.That(validator.Validate(request).IsValid, Is.True);
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void ValidateRejectsInvalidId(int id)
    {
        var validator = new DeleteTransactionCommandValidator();
        var request = new DeleteTransactionCommand { Id = id };

        Assert.That(validator.Validate(request).Errors.Any(x => x.PropertyName == "Id"), Is.True);
    }
}