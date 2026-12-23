using Categories.Application.UseCases.Categories.Commands.Create;

namespace Categories.Test.UseCases.Categories.Commands.Create;

public class CreateCategoryCommandValidatorTests
{
    [Test]
    public void ValidateAcceptsValidRequest()
    {
        var validator = new CreateCategoryCommandValidator();
        var request = new CreateCategoryCommand { Name = " Exemplo ", Type = "E" };

        Assert.That(validator.Validate(request).IsValid, Is.True);
    }

    [TestCase("")]
    [TestCase(" ")]
    public void ValidateRejectsEmptyName(string value)
    {
        var validator = new CreateCategoryCommandValidator();
        var request = new CreateCategoryCommand { Name = " Exemplo ", Type = "E" };
        request.Name = value;

        Assert.That(validator.Validate(request).Errors.Any(x => x.PropertyName == "Name"), Is.True);
    }

    [Test]
    public void ValidateRejectsLongName()
    {
        var validator = new CreateCategoryCommandValidator();
        var request = new CreateCategoryCommand { Name = " Exemplo ", Type = "E" };
        request.Name = new string('x', 101);

        Assert.That(validator.Validate(request).IsValid, Is.False);
    }

    [TestCase("")]
    [TestCase("X")]
    [TestCase("e")]
    public void ValidateRejectsInvalidType(string type)
    {
        var validator = new CreateCategoryCommandValidator();
        var request = new CreateCategoryCommand { Name = " Exemplo ", Type = "E" };
        request.Type = type;

        Assert.That(validator.Validate(request).Errors.Any(x => x.PropertyName == "Type"), Is.True);
    }
}