using Moq;
using Categories.Application.Exceptions;
using Categories.Application.Interfaces;
using Categories.Domain.Entities;
using Categories.Application.UseCases.Categories.Commands.Delete;

namespace Categories.Test.UseCases.Categories.Commands.Delete;

public class DeleteCategoryCommandTests
{
    [TestCase(false)]
    [TestCase(true)]
    public void HandleDoesNotDeleteWhenInUseOrServiceUnavailable(bool unavailable)
    {
        var repository = new Mock<IRepository<Category>>();
        var entity = new Category { Id = 1, Name = "Original", Type = "E" };
        repository.Setup(x => x.GetByIdAsync(1, CancellationToken.None)).ReturnsAsync(entity);
        var client = new Mock<ITransactionServiceClient>();
        var check = client.Setup(x => x.ExistsByCategoryAsync(1, CancellationToken.None));
        if (unavailable)
            check.ThrowsAsync(new HttpRequestException());
        else
            check.ReturnsAsync(true);

        var handler = new DeleteCategoryCommand.Handler(repository.Object, client.Object);
        var command = new DeleteCategoryCommand { Id = 1 };

        Assert.ThrowsAsync(unavailable ? typeof(HttpRequestException) : typeof(ConflictException), () => handler.Handle(command, CancellationToken.None));
        repository.Verify(x => x.Delete(It.IsAny<Category>()), Times.Never);
        repository.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task HandleDeletesEntityAndSavesChanges()
    {
        var entity = new Category { Id = 1, Name = "Original", Type = "E" };
        var repository = new Mock<IRepository<Category>>();
        repository.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        repository.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var client = new Mock<ITransactionServiceClient>();
        client.Setup(x => x.ExistsByCategoryAsync(1, CancellationToken.None)).ReturnsAsync(false);
        var handler = new DeleteCategoryCommand.Handler(repository.Object, client.Object);

        var response = await handler.Handle(new DeleteCategoryCommand { Id = 1 }, CancellationToken.None);

        Assert.That(response.Success, Is.True);
        repository.Verify(x => x.Delete(entity), Times.Once);
        repository.Verify(x => x.SaveChangesAsync(CancellationToken.None), Times.Once);
    }

    [Test]
    public void HandleThrowsWhenEntityDoesNotExist()
    {
        var repository = new Mock<IRepository<Category>>();
        repository.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((Category?)null);
        var client = new Mock<ITransactionServiceClient>();
        client.Setup(x => x.ExistsByCategoryAsync(1, CancellationToken.None)).ReturnsAsync(false);
        var handler = new DeleteCategoryCommand.Handler(repository.Object, client.Object);

        Assert.ThrowsAsync<KeyNotFoundException>(async () => await handler.Handle(new DeleteCategoryCommand { Id = 1 }, CancellationToken.None));
        repository.Verify(x => x.Delete(It.IsAny<Category>()), Times.Never);
        repository.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}