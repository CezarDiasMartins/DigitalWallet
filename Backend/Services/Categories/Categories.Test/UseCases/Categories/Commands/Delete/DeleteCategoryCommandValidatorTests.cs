using Categories.Application.UseCases.Categories.Commands.Delete;

namespace Categories.Test.UseCases.Categories.Commands.Delete;

public class DeleteCategoryCommandValidatorTests
{
    [Test]
    public void ValidateAcceptsValidRequest()
    {
        var validator = new DeleteCategoryCommandValidator();
        var request = new DeleteCategoryCommand { Id = 1 };

        Assert.That(validator.Validate(request).IsValid, Is.True);
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void ValidateRejectsInvalidId(int id)
    {
        var validator = new DeleteCategoryCommandValidator();
        var request = new DeleteCategoryCommand { Id = id };

        Assert.That(validator.Validate(request).Errors.Any(x => x.PropertyName == "Id"), Is.True);
    }
}