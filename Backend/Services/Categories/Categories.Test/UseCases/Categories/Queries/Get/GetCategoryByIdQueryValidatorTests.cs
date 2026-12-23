using Categories.Application.UseCases.Categories.Queries.Get;

namespace Categories.Test.UseCases.Categories.Queries.Get;

public class GetCategoryByIdQueryValidatorTests
{
    [Test]
    public void ValidateAcceptsValidRequest()
    {
        var validator = new GetCategoryByIdQueryValidator();
        var request = new GetCategoryByIdQuery { Id = 1 };

        Assert.That(validator.Validate(request).IsValid, Is.True);
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void ValidateRejectsInvalidId(int id)
    {
        var validator = new GetCategoryByIdQueryValidator();
        var request = new GetCategoryByIdQuery { Id = id };

        Assert.That(validator.Validate(request).Errors.Any(x => x.PropertyName == "Id"), Is.True);
    }
}