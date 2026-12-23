using Microsoft.EntityFrameworkCore;
using Categories.Domain.Entities;
using Categories.Infrastructure.Context;
using Categories.Infrastructure.Repositories;

namespace Categories.Test.Infrastructure.Repositories;

public class RepositoryTests
{
    [TestCase(0, 1, 10)]
    [TestCase(1, 11, 10)]
    [TestCase(2, 21, 1)]
    public async Task GetPagedAsyncUsesZeroBasedOffset(int page, int firstId, int count)
    {
        var options = new DbContextOptionsBuilder<CategoriesDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var context = new CategoriesDbContext(options);
        context.Categories.AddRange(Enumerable.Range(1, 21).Select(id => new Category { Id = id, Name = "Original", Type = "E", CreatedAt = DateTime.UtcNow }));
        await context.SaveChangesAsync();
        var repository = new Repository<Category>(context);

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
        var options = new DbContextOptionsBuilder<CategoriesDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        using var context = new CategoriesDbContext(options);
        var repository = new Repository<Category>(context);

        Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () => await repository.GetPagedAsync(-1, 10));
    }
}