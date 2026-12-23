using Categories.Application.UseCases.Categories.Commands.Update;

namespace Categories.Test.UseCases.Categories.Commands.Update;

public class UpdateCategoryCommandValidatorTests
{
    [Test]
    public void ValidateAcceptsValidRequest()
    {
        var validator = new UpdateCategoryCommandValidator();
        var request = new UpdateCategoryCommand { Id = 1, Name = " Atualizada ", Type = "S" };

        Assert.That(validator.Validate(request).IsValid, Is.True);
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void ValidateRejectsInvalidId(int id)
    {
        var validator = new UpdateCategoryCommandValidator();
        var request = new UpdateCategoryCommand { Name = " Atualizada ", Type = "S", Id = id };

        Assert.That(validator.Validate(request).Errors.Any(x => x.PropertyName == "Id"), Is.True);
    }
}