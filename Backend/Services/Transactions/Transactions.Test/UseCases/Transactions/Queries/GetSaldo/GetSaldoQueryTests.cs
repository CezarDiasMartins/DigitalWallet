using Moq;
using Transactions.Application.Interfaces;
using Transactions.Application.UseCases.Transactions.Queries.GetSaldo;
using Transactions.Domain.Entities;

namespace Transactions.Test.UseCases.Transactions.Queries.GetSaldo;

public class GetSaldoQueryTests
{
    [TestCase(20, 5)]
    [TestCase(25, 0)]
    [TestCase(30, -5)]
    public async Task CalculatesSaldoAndChecksCategoriesOnce(int expense, int expected)
    {
        var repository = new Mock<IRepository<Transaction>>();
        repository.Setup(x => x.GetAllAsync(CancellationToken.None)).ReturnsAsync(new List<Transaction>
        {
            new() { CategoryId = 1, Value = 12.50m },
            new() { CategoryId = 1, Value = 12.50m },
            new() { CategoryId = 2, Value = expense }
        });
        var client = new Mock<ICategoryServiceClient>();
        client.Setup(x => x.GetTypesAsync(CancellationToken.None)).ReturnsAsync(new Dictionary<int, string> { [1] = "E", [2] = "S" });
        var handler = new GetSaldoQuery.Handler(repository.Object, client.Object);

        var saldo = await handler.Handle(new GetSaldoQuery(), CancellationToken.None);

        Assert.That(saldo, Is.EqualTo((decimal)expected));
        client.Verify(x => x.GetTypesAsync(CancellationToken.None), Times.Once);
    }

    [TestCase(null)]
    [TestCase("X")]
    public void RejectsMissingOrInvalidCategoryType(string? type)
    {
        var repository = new Mock<IRepository<Transaction>>();
        repository.Setup(x => x.GetAllAsync(CancellationToken.None)).ReturnsAsync(new List<Transaction> { new() { CategoryId = 1, Value = 50 } });
        var types = new Dictionary<int, string>();
        if (type != null)
            types.Add(1, type);

        var client = new Mock<ICategoryServiceClient>();
        client.Setup(x => x.GetTypesAsync(CancellationToken.None)).ReturnsAsync(types);
        var handler = new GetSaldoQuery.Handler(repository.Object, client.Object);

        Assert.ThrowsAsync<HttpRequestException>(() => handler.Handle(new GetSaldoQuery(), CancellationToken.None));
    }

    [Test]
    public async Task ReturnsZeroWithoutCallingCategoriesWhenEmpty()
    {
        var repository = new Mock<IRepository<Transaction>>();
        repository.Setup(x => x.GetAllAsync(CancellationToken.None)).ReturnsAsync(new List<Transaction>());
        var handler = new GetSaldoQuery.Handler(repository.Object, new Mock<ICategoryServiceClient>(MockBehavior.Strict).Object);

        var saldo = await handler.Handle(new GetSaldoQuery(), CancellationToken.None);

        Assert.That(saldo, Is.Zero);
    }
}