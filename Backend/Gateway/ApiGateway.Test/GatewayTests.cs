using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using NUnit.Framework;

namespace ApiGateway.Test;

public class GatewayTests
{
    private readonly WebApplication services = WebApplication.CreateSlimBuilder().Build();
    private readonly WebApplicationFactory<Program> gateway = new();
    private HttpClient client = null!;

    [OneTimeSetUp]
    public async Task Start()
    {
        services.MapGet("/transactions/api/transaction/saldo", () => 125.50m);
        services.MapPost("/categories/api/category", (object body) => Results.Conflict(body));
        services.MapGet("/documents/api/document/1/download", () => Results.File("%PDF"u8.ToArray(), "application/pdf", "comprovante-1.pdf"));
        services.MapGet("/categories/api/category/1", (HttpContext context) => context.Abort());
        services.MapGet("/categories/api/category/2", (CancellationToken token) => Task.Delay(Timeout.Infinite, token));
        services.Urls.Add("http://127.0.0.1:0");
        await services.StartAsync();

        client = gateway.WithWebHostBuilder(builder =>
        {
            foreach (var cluster in new[] { "transactions", "categories", "documents" })
                builder.UseSetting($"ReverseProxy:Clusters:{cluster}:Destinations:api:Address", $"{services.Urls.Single()}/{cluster}/");

            builder.UseSetting("ReverseProxy:Clusters:categories:HttpRequest:ActivityTimeout", "00:00:01");
        }).CreateClient();
    }

    [OneTimeTearDown]
    public async Task Stop()
    {
        client?.Dispose();
        await gateway.DisposeAsync();
        await services.DisposeAsync();
    }

    [Test]
    public async Task RoutesSaldoToTransactions()
    {
        Assert.That(await client.GetFromJsonAsync<decimal>("/api/transaction/saldo"), Is.EqualTo(125.50m));
    }

    [Test]
    public async Task ForwardsBodyAndPreservesServiceErrors()
    {
        using var response = await client.PostAsJsonAsync("/api/category", new { name = "Aluguel" });
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        Assert.That(await response.Content.ReadAsStringAsync(), Is.EqualTo("""{"name":"Aluguel"}"""));
    }

    [Test]
    public async Task PreservesPdfAndDownloadHeaders()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/document/1/download");
        request.Headers.Add("Origin", "http://localhost:4200");
        using var response = await client.SendAsync(request);
        Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/pdf"));
        Assert.That(response.Content.Headers.ContentDisposition?.FileNameStar, Is.EqualTo("comprovante-1.pdf"));
        Assert.That(response.Headers.GetValues("Access-Control-Expose-Headers"), Contains.Item("Content-Disposition"));
        Assert.That(await response.Content.ReadAsByteArrayAsync(), Is.EqualTo("%PDF"u8.ToArray()));
    }

    [TestCase("http://localhost:4200", true)]
    [TestCase("https://example.org", false)]
    public async Task ChecksOriginOnPreflight(string origin, bool allowed)
    {
        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/category");
        request.Headers.Add("Origin", origin);
        request.Headers.Add("Access-Control-Request-Method", "POST");
        request.Headers.Add("Access-Control-Request-Headers", "content-type");
        using var response = await client.SendAsync(request);
        Assert.That(response.Headers.Contains("Access-Control-Allow-Origin"), Is.EqualTo(allowed));
        if (allowed)
            Assert.That(response.Headers.GetValues("Access-Control-Allow-Origin"), Contains.Item(origin));
    }

    [TestCase("/internal/categories/1/exists", HttpStatusCode.NotFound)]
    [TestCase("/internal/transactions/category/1/exists", HttpStatusCode.NotFound)]
    [TestCase("/api/category/1", HttpStatusCode.BadGateway)]
    [TestCase("/api/category/2", HttpStatusCode.GatewayTimeout)]
    public async Task ReturnsProblemDetailsForGatewayErrors(string path, HttpStatusCode status)
    {
        using var response = await client.GetAsync(path);
        Assert.That(response.StatusCode, Is.EqualTo(status));
        Assert.That(response.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
        Assert.That(await response.Content.ReadAsStringAsync(), Does.Not.Contain("127.0.0.1"));
    }
}