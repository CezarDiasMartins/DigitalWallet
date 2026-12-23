using Categories.Application.UseCases.Categories.Queries.List;

namespace Categories.Test.UseCases.Categories.Queries.List;

public class ListCategoriesQueryValidatorTests
{
    [TestCase(0, 10)]
    [TestCase(1, 100)]
    public void ValidateAcceptsValidPage(int page, int quantityData)
    {
        var validator = new ListCategoriesQueryValidator();

        Assert.That(validator.Validate(new ListCategoriesQuery { Page = page, QuantityData = quantityData }).IsValid, Is.True);
    }

    [TestCase(-1, 10)]
    [TestCase(0, 0)]
    [TestCase(0, 101)]
    [TestCase(int.MaxValue, 100)]
    public void ValidateRejectsInvalidPagination(int page, int quantityData)
    {
        var validator = new ListCategoriesQueryValidator();

        Assert.That(validator.Validate(new ListCategoriesQuery { Page = page, QuantityData = quantityData }).IsValid, Is.False);
    }
}