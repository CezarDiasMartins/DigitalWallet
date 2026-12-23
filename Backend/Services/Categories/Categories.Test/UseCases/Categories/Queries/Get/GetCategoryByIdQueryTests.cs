using Moq;
using Categories.Application.Interfaces;
using Categories.Domain.Entities;
using Categories.Test.Support;
using Categories.Application.UseCases.Categories.Queries.Get;

namespace Categories.Test.UseCases.Categories.Queries.Get;

public class GetCategoryByIdQueryTests
{
    [Test]
    public async Task HandleReturnsRequestedEntity()
    {
        var entity = new Category { Id = 1, Name = "Original", Type = "E" };
        var repository = new Mock<IRepository<Category>>();
        repository.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        var handler = new GetCategoryByIdQuery.Handler(repository.Object, TestMapper.Create());

        var response = await handler.Handle(new GetCategoryByIdQuery { Id = 1 }, CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(response.Success, Is.True);
            Assert.That(response.Data?.Id, Is.EqualTo(1));
            Assert.That(response.Data?.Name, Is.EqualTo("Original"));
        });
    }

    [Test]
    public void HandleThrowsWhenEntityDoesNotExist()
    {
        var repository = new Mock<IRepository<Category>>();
        repository.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Category?)null);
        var handler = new GetCategoryByIdQuery.Handler(repository.Object, TestMapper.Create());

        Assert.ThrowsAsync<KeyNotFoundException>(async () => await handler.Handle(new GetCategoryByIdQuery { Id = 1 }, CancellationToken.None));
    }
}