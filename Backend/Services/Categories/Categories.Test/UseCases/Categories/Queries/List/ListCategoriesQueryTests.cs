using Moq;
using Categories.Application.Interfaces;
using Categories.Domain.Entities;
using Categories.Test.Support;
using Categories.Application.UseCases.Categories.Queries.List;

namespace Categories.Test.UseCases.Categories.Queries.List;

public class ListCategoriesQueryTests
{
    [TestCase(0, false, true)]
    [TestCase(1, true, false)]
    public async Task HandleReturnsPageAndNavigation(int page, bool previous, bool next)
    {
        var data = new List<Category> { new() { Id = page + 1, Name = "Original", Type = "E" } };
        var repository = new Mock<IRepository<Category>>();
        repository.Setup(x => x.GetPagedAsync(page, 1, It.IsAny<CancellationToken>())).ReturnsAsync((data, 2));
        var handler = new ListCategoriesQuery.Handler(repository.Object, TestMapper.Create());

        var response = await handler.Handle(new ListCategoriesQuery { Page = page, QuantityData = 1 }, CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(response.Data.Single().Id, Is.EqualTo(page + 1));
            Assert.That(response.Page, Is.EqualTo(page));
            Assert.That(response.QuantityData, Is.EqualTo(1));
            Assert.That(response.TotalData, Is.EqualTo(2));
            Assert.That(response.TotalPage, Is.EqualTo(2));
            Assert.That(response.Previous, Is.EqualTo(previous));
            Assert.That(response.Next, Is.EqualTo(next));
        });
        repository.Verify(x => x.GetPagedAsync(page, 1, CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task HandleReturnsEmptyFirstPage()
    {
        var repository = new Mock<IRepository<Category>>();
        repository.Setup(x => x.GetPagedAsync(0, 10, It.IsAny<CancellationToken>())).ReturnsAsync((new List<Category>(), 0));
        var handler = new ListCategoriesQuery.Handler(repository.Object, TestMapper.Create());

        var response = await handler.Handle(new ListCategoriesQuery(), CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(response.Page, Is.Zero);
            Assert.That(response.Data, Is.Empty);
            Assert.That(response.TotalPage, Is.Zero);
            Assert.That(response.Previous, Is.False);
            Assert.That(response.Next, Is.False);
        });
    }
}