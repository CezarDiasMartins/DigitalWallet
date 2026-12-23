using System.Net.Http.Json;
using Transactions.Application.Interfaces;

namespace Transactions.Infrastructure.Clients;

public sealed class CategoryServiceClient(HttpClient httpClient) : ICategoryServiceClient
{
    public async Task<bool> ExistsAsync(int categoryId, CancellationToken cancellationToken)
    {
        try
        {
            return await httpClient.GetFromJsonAsync<bool>($"/internal/categories/{categoryId}/exists", cancellationToken);
        }
        catch (Exception exception) when (exception is System.Text.Json.JsonException || exception is OperationCanceledException && !cancellationToken.IsCancellationRequested)
        {
            throw new HttpRequestException("Falha ao consultar o serviço.", exception);
        }
    }
}