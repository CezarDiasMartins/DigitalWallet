using Moq;
using Transactions.Application.Interfaces;
using Transactions.Domain.Entities;
using Transactions.Test.Support;
using Transactions.Application.UseCases.Transactions.Commands.Create;

namespace Transactions.Test.UseCases.Transactions.Commands.Create;

public class CreateTransactionCommandTests
{
    [Test]
    public async Task HandleAddsEntityAndSavesChanges()
    {
        var repository = new Mock<IRepository<Transaction>>();
        repository.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var handler = new CreateTransactionCommand.Handler(repository.Object, TestMapper.Create());

        var response = await handler.Handle(new CreateTransactionCommand { Title = " Exemplo ", Value = 25, CategoryId = 1 }, CancellationToken.None);

        Assert.That(response.Success, Is.True);
        repository.Verify(x => x.Add(It.Is<Transaction>(entity => entity.Title == "Exemplo" && entity.CreatedAt != default && entity.CreatedAt.Kind == DateTimeKind.Utc)), Times.Once);
        repository.Verify(x => x.SaveChangesAsync(CancellationToken.None), Times.Once);
    }
}