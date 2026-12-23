using Moq;
using Transactions.Application.Interfaces;
using Transactions.Domain.Entities;
using Transactions.Test.Support;
using Transactions.Application.UseCases.Transactions.Queries.GetAll;

namespace Transactions.Test.UseCases.Transactions.Queries.GetAll;

public class GetTransactionsQueryTests
{
    [Test]
    public async Task HandleReturnsAllEntities()
    {
        var data = new List<Transaction> { new() { Id = 1, Title = "Original", Value = 25, CategoryId = 1 }, new() { Id = 2, Title = "Original", Value = 25, CategoryId = 1 } };
        var repository = new Mock<IRepository<Transaction>>();
        repository.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(data);
        var handler = new GetTransactionsQuery.Handler(repository.Object, TestMapper.Create());

        var response = await handler.Handle(new GetTransactionsQuery(), CancellationToken.None);

        Assert.That(response.Data?.Select(x => x.Id), Is.EqualTo(new[] { 1, 2 }));
        repository.Verify(x => x.GetAllAsync(CancellationToken.None), Times.Once);
    }

    [Test]
    public async Task HandleReturnsEmptyCollectionWhenThereAreNoEntities()
    {
        var repository = new Mock<IRepository<Transaction>>();
        repository.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<Transaction>());
        var handler = new GetTransactionsQuery.Handler(repository.Object, TestMapper.Create());

        var response = await handler.Handle(new GetTransactionsQuery(), CancellationToken.None);

        Assert.That(response.Data, Is.Empty);
    }
}