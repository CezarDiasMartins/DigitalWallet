using System.Net.Http.Json;
using Categories.Application.Interfaces;

namespace Categories.Infrastructure.Clients;

public sealed class TransactionServiceClient(HttpClient httpClient) : ITransactionServiceClient
{
    public async Task<bool> ExistsByCategoryAsync(int categoryId, CancellationToken cancellationToken)
    {
        try
        {
            return await httpClient.GetFromJsonAsync<bool>($"/internal/transactions/category/{categoryId}/exists", cancellationToken);
        }
        catch (Exception exception) when (exception is System.Text.Json.JsonException || exception is OperationCanceledException && !cancellationToken.IsCancellationRequested)
        {
            throw new HttpRequestException("Falha ao consultar o serviço.", exception);
        }
    }
}