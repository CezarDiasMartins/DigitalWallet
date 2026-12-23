using Microsoft.EntityFrameworkCore;
using Transactions.Domain.Entities;
using Transactions.Infrastructure.Context;
using Transactions.Infrastructure.Repositories;

namespace Transactions.Test.Infrastructure.Repositories;

public class RepositoryTests
{
    [TestCase(0, 1, 10)]
    [TestCase(1, 11, 10)]
    [TestCase(2, 21, 1)]
    public async Task GetPagedAsyncUsesZeroBasedOffset(int page, int firstId, int count)
    {
        var options = new DbContextOptionsBuilder<TransactionsDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var context = new TransactionsDbContext(options);
        context.Transactions.AddRange(Enumerable.Range(1, 21).Select(id => new Transaction { Id = id, Title = "Original", Value = 25, CategoryId = 1, CreatedAt = DateTime.UtcNow }));
        await context.SaveChangesAsync();
        var repository = new Repository<Transaction>(context);

        var (data, totalData) = await repository.GetPagedAsync(page, 10);

        Assert.Multiple(() =>
        {
            Assert.That(data, Has.Count.EqualTo(count));
            Assert.That(data.First().Id, Is.EqualTo(firstId));
            Assert.That(totalData, Is.EqualTo(21));
        });
    }

    [Test]
    public void GetPagedAsyncRejectsNegativePage()
    {
        var options = new DbContextOptionsBuilder<TransactionsDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using var context = new TransactionsDbContext(options);
        var repository = new Repository<Transaction>(context);

        Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () => await repository.GetPagedAsync(-1, 10));
    }
}