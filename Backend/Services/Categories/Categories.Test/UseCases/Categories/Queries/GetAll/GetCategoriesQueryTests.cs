using Moq;
using Categories.Application.Interfaces;
using Categories.Domain.Entities;
using Categories.Test.Support;
using Categories.Application.UseCases.Categories.Queries.GetAll;

namespace Categories.Test.UseCases.Categories.Queries.GetAll;

public class GetCategoriesQueryTests
{
    [Test]
    public async Task HandleReturnsAllEntities()
    {
        var data = new List<Category> { new() { Id = 1, Name = "Original", Type = "E" }, new() { Id = 2, Name = "Original", Type = "E" } };
        var repository = new Mock<IRepository<Category>>();
        repository.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(data);
        var handler = new GetCategoriesQuery.Handler(repository.Object, TestMapper.Create());

        var response = await handler.Handle(new GetCategoriesQuery(), CancellationToken.None);

        Assert.That(response.Data?.Select(x => x.Id), Is.EqualTo(new[] { 1, 2 }));
        repository.Verify(x => x.GetAllAsync(CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task HandleReturnsEmptyCollectionWhenThereAreNoEntities()
    {
        var repository = new Mock<IRepository<Category>>();
        repository.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<Category>());
        var handler = new GetCategoriesQuery.Handler(repository.Object, TestMapper.Create());

        var response = await handler.Handle(new GetCategoriesQuery(), CancellationToken.None);

        Assert.That(response.Data, Is.Empty);
    }
}