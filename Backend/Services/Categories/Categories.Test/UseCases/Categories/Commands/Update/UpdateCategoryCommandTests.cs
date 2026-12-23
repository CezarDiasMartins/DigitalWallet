using Moq;
using System.Text.Json;
using Categories.Application.Interfaces;
using Categories.Domain.Entities;
using Categories.Test.Support;
using Categories.Application.UseCases.Categories.Commands.Update;

namespace Categories.Test.UseCases.Categories.Commands.Update;

public class UpdateCategoryCommandTests
{
    [Test]
    public void UpdateBodyContainsOnlyName()
    {
        var command = new UpdateCategoryCommand { Id = 1, Name = "Original" };
        var json = JsonSerializer.Serialize(command, JsonSerializerOptions.Web);

        Assert.That(json, Is.EqualTo("""{"name":"Original"}"""));
    }

    [Test]
    public async Task HandleUpdatesNameAndIgnoresTypeInBody()
    {
        var createdAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var entity = new Category { Id = 1, Name = "Original", Type = "E", CreatedAt = createdAt };
        var repository = new Mock<IRepository<Category>>();
        repository.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        repository.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var handler = new UpdateCategoryCommand.Handler(repository.Object, TestMapper.Create());

        const string json = """{"name":" Atualizada ","type":"S"}""";
        var command = JsonSerializer.Deserialize<UpdateCategoryCommand>(json, JsonSerializerOptions.Web)!;
        command.Id = 1;
        var response = await handler.Handle(command, CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(response.Success, Is.True);
            Assert.That(entity.Id, Is.EqualTo(1));
            Assert.That(entity.Name, Is.EqualTo("Atualizada"));
            Assert.That(entity.Type, Is.EqualTo("E"));
            Assert.That(entity.CreatedAt, Is.EqualTo(createdAt));
            Assert.That(entity.UpdatedAt, Is.Not.Null);
        });
        repository.Verify(x => x.SaveChangesAsync(CancellationToken.None), Times.Once);
    }

    [Test]
    public void HandleThrowsWhenEntityDoesNotExist()
    {
        var repository = new Mock<IRepository<Category>>();
        repository.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Category?)null);
        var handler = new UpdateCategoryCommand.Handler(repository.Object, TestMapper.Create());

        Assert.ThrowsAsync<KeyNotFoundException>(async () => await handler.Handle(new UpdateCategoryCommand { Id = 1, Name = " Atualizada " }, CancellationToken.None));
        repository.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}