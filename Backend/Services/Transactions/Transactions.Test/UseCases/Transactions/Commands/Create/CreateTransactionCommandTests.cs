using Moq;
using Transactions.Application.Interfaces;
using Transactions.Domain.Entities;
using Transactions.Test.Support;
using Transactions.Application.UseCases.Transactions.Commands.Create;

namespace Transactions.Test.UseCases.Transactions.Commands.Create;

public class CreateTransactionCommandTests
{
    [TestCase(false)]
    [TestCase(true)]
    public void HandleRejectsMissingCategoryOrServiceUnavailable(bool unavailable)
    {
        var repository = new Mock<IRepository<Transaction>>();
        var client = new Mock<ICategoryServiceClient>();
        var check = client.Setup(x => x.ExistsAsync(1, CancellationToken.None));
        if (unavailable)
            check.ThrowsAsync(new HttpRequestException());
        else
            check.ReturnsAsync(false);

        var handler = new CreateTransactionCommand.Handler(repository.Object, TestMapper.Create(), client.Object);
        var command = new CreateTransactionCommand { Title = "Exemplo", Value = 50, CategoryId = 1 };

        Assert.ThrowsAsync(unavailable ? typeof(HttpRequestException) : typeof(KeyNotFoundException), () => handler.Handle(command, CancellationToken.None));
        repository.Verify(x => x.Add(It.IsAny<Transaction>()), Times.Never);
        repository.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task HandleAddsEntityAndSavesChanges()
    {
        var repository = new Mock<IRepository<Transaction>>();
        repository.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var client = new Mock<ICategoryServiceClient>();
        client.Setup(x => x.ExistsAsync(1, CancellationToken.None)).ReturnsAsync(true);
        var handler = new CreateTransactionCommand.Handler(repository.Object, TestMapper.Create(), client.Object);

        var response = await handler.Handle(new CreateTransactionCommand { Title = " Exemplo ", Value = 25, CategoryId = 1 }, CancellationToken.None);

        Assert.That(response.Success, Is.True);
        repository.Verify(x => x.Add(It.Is<Transaction>(entity => entity.Title == "Exemplo" && entity.CreatedAt != default && entity.CreatedAt.Kind == DateTimeKind.Utc)), Times.Once);
        repository.Verify(x => x.SaveChangesAsync(CancellationToken.None), Times.Once);
    }
}