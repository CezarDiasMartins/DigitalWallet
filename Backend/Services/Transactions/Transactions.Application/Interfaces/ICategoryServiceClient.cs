namespace Transactions.Application.Interfaces;

public interface ICategoryServiceClient
{
    Task<bool> ExistsAsync(int categoryId, CancellationToken cancellationToken);
    Task<Dictionary<int, string>> GetTypesAsync(CancellationToken cancellationToken);
}