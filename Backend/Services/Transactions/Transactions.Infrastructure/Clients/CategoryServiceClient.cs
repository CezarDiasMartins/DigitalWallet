using System.Net.Http.Json;
using Transactions.Application.Interfaces;

namespace Transactions.Infrastructure.Clients;

public sealed class CategoryServiceClient(HttpClient httpClient) : ICategoryServiceClient
{
    private sealed record Category(int Id, string Type);
    private sealed record CategoriesResponse(Category[] Data);

    public Task<bool> ExistsAsync(int categoryId, CancellationToken cancellationToken)
    {
        return GetAsync<bool>($"/internal/categories/{categoryId}/exists", cancellationToken);
    }

    public async Task<Dictionary<int, string>> GetTypesAsync(CancellationToken cancellationToken)
    {
        var response = await GetAsync<CategoriesResponse>("/api/category", cancellationToken);
        return response.Data?.ToDictionary(x => x.Id, x => x.Type) ?? throw new HttpRequestException("Resposta de categorias inválida.");
    }

    private async Task<T> GetAsync<T>(string path, CancellationToken cancellationToken)
    {
        try
        {
            return await httpClient.GetFromJsonAsync<T>(path, cancellationToken) ?? throw new HttpRequestException("Resposta vazia.");
        }
        catch (Exception exception) when (exception is System.Text.Json.JsonException || exception is OperationCanceledException && !cancellationToken.IsCancellationRequested)
        {
            throw new HttpRequestException("Falha ao consultar o serviço.", exception);
        }
    }
}