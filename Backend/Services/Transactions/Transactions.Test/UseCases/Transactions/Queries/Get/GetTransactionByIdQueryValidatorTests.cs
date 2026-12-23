using Transactions.Application.UseCases.Transactions.Queries.Get;

namespace Transactions.Test.UseCases.Transactions.Queries.Get;

public class GetTransactionByIdQueryValidatorTests
{
    [Test]
    public void ValidateAcceptsValidRequest()
    {
        var validator = new GetTransactionByIdQueryValidator();
        var request = new GetTransactionByIdQuery { Id = 1 };

        Assert.That(validator.Validate(request).IsValid, Is.True);
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void ValidateRejectsInvalidId(int id)
    {
        var validator = new GetTransactionByIdQueryValidator();
        var request = new GetTransactionByIdQuery { Id = id };

        Assert.That(validator.Validate(request).Errors.Any(x => x.PropertyName == "Id"), Is.True);
    }
}