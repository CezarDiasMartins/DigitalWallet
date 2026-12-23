using Moq;
using Transactions.Application.Interfaces;
using Transactions.Domain.Entities;
using Transactions.Application.UseCases.Transactions.Commands.Delete;

namespace Transactions.Test.UseCases.Transactions.Commands.Delete;

public class DeleteTransactionCommandTests
{
    [Test]
    public async Task HandleDeletesEntityAndSavesChanges()
    {
        var entity = new Transaction { Id = 1, Title = "Original", Value = 25, CategoryId = 1 };
        var repository = new Mock<IRepository<Transaction>>();
        repository.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        repository.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var handler = new DeleteTransactionCommand.Handler(repository.Object);

        var response = await handler.Handle(new DeleteTransactionCommand { Id = 1 }, CancellationToken.None);

        Assert.That(response.Success, Is.True);
        repository.Verify(x => x.Delete(entity), Times.Once);
        repository.Verify(x => x.SaveChangesAsync(CancellationToken.None), Times.Once);
    }

    [Test]
    public void HandleThrowsWhenEntityDoesNotExist()
    {
        var repository = new Mock<IRepository<Transaction>>();
        repository.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Transaction?)null);
        var handler = new DeleteTransactionCommand.Handler(repository.Object);

        Assert.ThrowsAsync<KeyNotFoundException>(async () => await handler.Handle(new DeleteTransactionCommand { Id = 1 }, CancellationToken.None));
        repository.Verify(x => x.Delete(It.IsAny<Transaction>()), Times.Never);
        repository.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}