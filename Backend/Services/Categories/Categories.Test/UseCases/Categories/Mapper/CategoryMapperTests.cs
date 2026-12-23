using Categories.Domain.Entities;
using Categories.Application.UseCases.Categories.Commands.Update;
using Categories.Test.Support;

namespace Categories.Test.UseCases.Categories.Mapper;

public class CategoryMapperTests
{
    [Test]
    public void MapUpdatePreservesIdAndDates()
    {
        var createdAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var updatedAt = createdAt.AddDays(1);
        var entity = new Category { Id = 1, Name = "Original", Type = "E", CreatedAt = createdAt, UpdatedAt = updatedAt };
        var mapper = TestMapper.Create();

        mapper.Map(new UpdateCategoryCommand { Id = 99, Name = " Atualizada ", Type = "S" }, entity);

        Assert.Multiple(() =>
        {
            Assert.That(entity.Id, Is.EqualTo(1));
            Assert.That(entity.CreatedAt, Is.EqualTo(createdAt));
            Assert.That(entity.UpdatedAt, Is.EqualTo(updatedAt));
            Assert.That(entity.Name, Is.EqualTo("Atualizada"));
        });
    }
}