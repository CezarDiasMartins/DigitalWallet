using Microsoft.EntityFrameworkCore;
using Transactions.Application.UseCases.Transactions.Queries.ExistsByCategory;
using Transactions.Domain.Entities;
using Transactions.Infrastructure.Context;
using Transactions.Infrastructure.Repositories;

namespace Transactions.Test.UseCases.Transactions.Queries.ExistsByCategory;

public class ExistsByCategoryQueryTests
{
    [TestCase(2, true)]
    [TestCase(1, false)]
    public async Task HandleChecksCategoryId(int categoryId, bool expected)
    {
        var options = new DbContextOptionsBuilder<TransactionsDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var context = new TransactionsDbContext(options);
        context.Transactions.Add(new Transaction { Id = 1, Title = "Exemplo", Value = 25, CategoryId = 2, CreatedAt = DateTime.UtcNow });
        await context.SaveChangesAsync();
        var handler = new ExistsByCategoryQuery.Handler(new Repository<Transaction>(context));

        var result = await handler.Handle(new ExistsByCategoryQuery(categoryId), CancellationToken.None);

        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void ValidatorRejectsInvalidCategoryId(int categoryId)
    {
        var result = new ExistsByCategoryQueryValidator().Validate(new ExistsByCategoryQuery(categoryId));

        Assert.That(result.IsValid, Is.False);
    }
}