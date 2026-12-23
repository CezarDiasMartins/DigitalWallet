using Transactions.Application.UseCases.Transactions.Queries.List;

namespace Transactions.Test.UseCases.Transactions.Queries.List;

public class ListTransactionsQueryValidatorTests
{
    [TestCase(0, 10)]
    [TestCase(1, 100)]
    public void ValidateAcceptsValidPage(int page, int quantityData)
    {
        var validator = new ListTransactionsQueryValidator();

        Assert.That(validator.Validate(new ListTransactionsQuery { Page = page, QuantityData = quantityData }).IsValid, Is.True);
    }

    [TestCase(-1, 10)]
    [TestCase(0, 0)]
    [TestCase(0, 101)]
    [TestCase(int.MaxValue, 100)]
    public void ValidateRejectsInvalidPagination(int page, int quantityData)
    {
        var validator = new ListTransactionsQueryValidator();

        Assert.That(validator.Validate(new ListTransactionsQuery { Page = page, QuantityData = quantityData }).IsValid, Is.False);
    }
}