using System.Net;
using System.Net.Http.Json;
using Transactions.Infrastructure.Clients;

namespace Transactions.Test.Infrastructure.Clients;

public class CategoryServiceClientTests
{
    private sealed class Handler(HttpResponseMessage response) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Assert.That(request.Method, Is.EqualTo(HttpMethod.Get));
            Assert.That(request.RequestUri!.AbsolutePath, Is.EqualTo("/api/category"));
            return Task.FromResult(response);
        }
    }

    [Test]
    public async Task ReadsCategoryTypesFromData()
    {
        using var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = JsonContent.Create(new { success = true, data = new[] { new { id = 3, name = "Salário", type = "E" }, new { id = 7, name = "Aluguel", type = "S" } } })
        };
        using var http = new HttpClient(new Handler(response)) { BaseAddress = new Uri("http://categories-api") };
        var client = new CategoryServiceClient(http);

        var types = await client.GetTypesAsync(CancellationToken.None);

        Assert.That(types, Is.EquivalentTo(new Dictionary<int, string> { [3] = "E", [7] = "S" }));
    }

    [Test]
    public void RejectsUnavailableService()
    {
        using var response = new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
        using var http = new HttpClient(new Handler(response)) { BaseAddress = new Uri("http://categories-api") };
        var client = new CategoryServiceClient(http);

        Assert.ThrowsAsync<HttpRequestException>(() => client.GetTypesAsync(CancellationToken.None));
    }
}