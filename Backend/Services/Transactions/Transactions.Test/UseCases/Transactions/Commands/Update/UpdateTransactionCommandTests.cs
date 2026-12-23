using Moq;
using Transactions.Application.Interfaces;
using Transactions.Domain.Entities;
using Transactions.Test.Support;
using Transactions.Application.UseCases.Transactions.Commands.Update;

namespace Transactions.Test.UseCases.Transactions.Commands.Update;

public class UpdateTransactionCommandTests
{
    [Test]
    public async Task HandleUpdatesEntityAndPreservesCreationDate()
    {
        var createdAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var entity = new Transaction { Id = 1, Title = "Original", Value = 25, CategoryId = 1, CreatedAt = createdAt };
        var repository = new Mock<IRepository<Transaction>>();
        repository.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        repository.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var handler = new UpdateTransactionCommand.Handler(repository.Object, TestMapper.Create());

        var response = await handler.Handle(new UpdateTransactionCommand { Id = 1, Title = " Atualizada ", Value = 50, CategoryId = 2 }, CancellationToken.None);

        Assert.Multiple(() =>
        {
            Assert.That(response.Success, Is.True);
            Assert.That(entity.Id, Is.EqualTo(1));
            Assert.That(entity.Title, Is.EqualTo("Atualizada"));
            Assert.That(entity.Value, Is.EqualTo(50));
            Assert.That(entity.CategoryId, Is.EqualTo(2));
            Assert.That(entity.CreatedAt, Is.EqualTo(createdAt));
            Assert.That(entity.UpdatedAt, Is.Not.Null);
        });
        repository.Verify(x => x.SaveChangesAsync(CancellationToken.None), Times.Once);
    }

    [Test]
    public void HandleThrowsWhenEntityDoesNotExist()
    {
        var repository = new Mock<IRepository<Transaction>>();
        repository.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Transaction?)null);
        var handler = new UpdateTransactionCommand.Handler(repository.Object, TestMapper.Create());

        Assert.ThrowsAsync<KeyNotFoundException>(async () => await handler.Handle(new UpdateTransactionCommand { Id = 1, Title = " Atualizada ", Value = 50, CategoryId = 2 }, CancellationToken.None));
        repository.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}