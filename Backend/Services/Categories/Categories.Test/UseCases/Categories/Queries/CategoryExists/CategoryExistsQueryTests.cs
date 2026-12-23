using Microsoft.EntityFrameworkCore;
using Categories.Application.UseCases.Categories.Queries.CategoryExists;
using Categories.Domain.Entities;
using Categories.Infrastructure.Context;
using Categories.Infrastructure.Repositories;

namespace Categories.Test.UseCases.Categories.Queries.CategoryExists;

public class CategoryExistsQueryTests
{
    [TestCase(2, true)]
    [TestCase(1, false)]
    public async Task HandleChecksCategoryId(int categoryId, bool expected)
    {
        var options = new DbContextOptionsBuilder<CategoriesDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var context = new CategoriesDbContext(options);
        context.Categories.Add(new Category { Id = 2, Name = "Exemplo", Type = "E" });
        await context.SaveChangesAsync();
        var handler = new CategoryExistsQuery.Handler(new Repository<Category>(context));

        var result = await handler.Handle(new CategoryExistsQuery(categoryId), CancellationToken.None);

        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void ValidatorRejectsInvalidCategoryId(int categoryId)
    {
        var result = new CategoryExistsQueryValidator().Validate(new CategoryExistsQuery(categoryId));

        Assert.That(result.IsValid, Is.False);
    }
}