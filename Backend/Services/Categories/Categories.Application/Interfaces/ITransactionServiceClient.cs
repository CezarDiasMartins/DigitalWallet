namespace Categories.Application.Interfaces;

public interface ITransactionServiceClient
{
    Task<bool> ExistsByCategoryAsync(int categoryId, CancellationToken cancellationToken);
}