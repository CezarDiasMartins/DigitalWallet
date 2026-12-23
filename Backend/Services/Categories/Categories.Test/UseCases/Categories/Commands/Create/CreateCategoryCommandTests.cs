using Moq;
using Categories.Application.Interfaces;
using Categories.Domain.Entities;
using Categories.Test.Support;
using Categories.Application.UseCases.Categories.Commands.Create;

namespace Categories.Test.UseCases.Categories.Commands.Create;

public class CreateCategoryCommandTests
{
    [Test]
    public async Task HandleAddsEntityAndSavesChanges()
    {
        var repository = new Mock<IRepository<Category>>();
        repository.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var handler = new CreateCategoryCommand.Handler(repository.Object, TestMapper.Create());

        var response = await handler.Handle(new CreateCategoryCommand { Name = " Exemplo ", Type = "E" }, CancellationToken.None);

        Assert.That(response.Success, Is.True);
        repository.Verify(x => x.Add(It.Is<Category>(entity => entity.Name == "Exemplo" && entity.CreatedAt != default && entity.CreatedAt.Kind == DateTimeKind.Utc)), Times.Once);
        repository.Verify(x => x.SaveChangesAsync(CancellationToken.None), Times.Once);
    }
}