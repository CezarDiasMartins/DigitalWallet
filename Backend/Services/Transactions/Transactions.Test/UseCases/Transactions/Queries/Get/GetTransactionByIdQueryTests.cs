using Moq;
using Transactions.Application.Interfaces;
using Transactions.Domain.Entities;
using Transactions.Test.Support;
using Transactions.Application.UseCases.Transactions.Queries.Get;

namespace Transactions.Test.UseCases.Transactions.Queries.Get;

public class GetTransactionByIdQueryTests
{
    [Test]
    public async Task HandleReturnsRequestedEntity()
    {
        var entity = new Transaction { Id = 1, Title = "Original", Value = 25, CategoryId = 1 };
        var repository = new Mock<IRepository<Transaction>>();
        repository.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        var handler = new GetTransactionByIdQuery.Handler(repository.Object, TestMapper.Create());

        var response = await handler.Handle(new GetTransactionByIdQuery { Id = 1 }, CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(response.Success, Is.True);
            Assert.That(response.Data?.Id, Is.EqualTo(1));
            Assert.That(response.Data?.Title, Is.EqualTo("Original"));
        });
    }

    [Test]
    public void HandleThrowsWhenEntityDoesNotExist()
    {
        var repository = new Mock<IRepository<Transaction>>();
        repository.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Transaction?)null);
        var handler = new GetTransactionByIdQuery.Handler(repository.Object, TestMapper.Create());

        Assert.ThrowsAsync<KeyNotFoundException>(async () => await handler.Handle(new GetTransactionByIdQuery { Id = 1 }, CancellationToken.None));
    }
}