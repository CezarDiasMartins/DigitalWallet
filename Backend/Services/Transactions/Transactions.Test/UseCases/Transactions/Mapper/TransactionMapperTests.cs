using Transactions.Domain.Entities;
using Transactions.Application.UseCases.Transactions.Commands.Update;
using Transactions.Test.Support;

namespace Transactions.Test.UseCases.Transactions.Mapper;

public class TransactionMapperTests
{
    [Test]
    public void MapUpdatePreservesIdAndDates()
    {
        var createdAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var updatedAt = createdAt.AddDays(1);
        var entity = new Transaction { Id = 1, Title = "Original", Value = 25, CategoryId = 1, CreatedAt = createdAt, UpdatedAt = updatedAt };
        var mapper = TestMapper.Create();

        mapper.Map(new UpdateTransactionCommand { Id = 99, Title = " Atualizada ", Value = 50, CategoryId = 2 }, entity);

        Assert.Multiple(() =>
        {
            Assert.That(entity.Id, Is.EqualTo(1));
            Assert.That(entity.CreatedAt, Is.EqualTo(createdAt));
            Assert.That(entity.UpdatedAt, Is.EqualTo(updatedAt));
            Assert.That(entity.Title, Is.EqualTo("Atualizada"));
        });
    }
}