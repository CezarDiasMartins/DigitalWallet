using System.Net;
using System.Text;
using Documents.API.Controllers;
using Documents.API.Receipts;
using Documents.Shared;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using QuestPDF.Infrastructure;

namespace Documents.Test;

public class ReceiptTests
{
    private sealed class Clients : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => new(new Handler()) { BaseAddress = new Uri($"http://{name}") };
    }

    private sealed class Handler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var json = request.RequestUri!.AbsoluteUri switch
            {
                "http://transactions/api/transaction/42" => """{"data":{"id":42,"title":"Almoço","value":35.50,"categoryId":7,"createdAt":"2026-03-04T15:00:00Z"}}""",
                "http://categories/api/category/7" => """{"data":{"name":"Alimentação","type":"S"}}""",
                _ => null
            };
            var response = json == null ? new HttpResponseMessage(HttpStatusCode.NotFound) : new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            return Task.FromResult(response);
        }
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void RejectsInvalidTransactionId(int id)
    {
        var result = new RequestReceiptCommandValidator().Validate(new RequestReceiptCommand(id));
        Assert.That(result.IsValid, Is.False);
    }

    [Test]
    public async Task GeneratesAndDownloadsReceipt()
    {
        QuestPDF.Settings.License = LicenseType.Community;
        var services = new ServiceCollection();
        services.AddSingleton<IHttpClientFactory>(new Clients());
        services.AddMediatR(config => config.RegisterServicesFromAssemblyContaining<RequestReceiptCommand>());
        services.AddMassTransit(bus =>
        {
            bus.AddRequestClient<GenerateReceipt>(new Uri($"queue:{GenerateReceipt.Queue}"), RequestTimeout.After(s: 15));
            bus.AddConsumer<Worker.Worker>().Endpoint(endpoint => endpoint.Name = GenerateReceipt.Queue);
            bus.UsingInMemory((context, cfg) => cfg.ConfigureEndpoints(context));
        });

        await using var provider = services.BuildServiceProvider();
        var bus = provider.GetRequiredService<IBusControl>();
        await bus.StartAsync();
        try
        {
            await using var scope = provider.CreateAsyncScope();
            var sender = scope.ServiceProvider.GetRequiredService<ISender>();
            var controller = new DocumentController(sender, new RequestReceiptCommandValidator());
            var invalid = await controller.Download(0, CancellationToken.None);
            Assert.That(invalid, Is.TypeOf<BadRequestObjectResult>());
            var missing = await controller.Download(99, CancellationToken.None);
            Assert.That(missing, Is.TypeOf<NotFoundObjectResult>());

            var download = (FileContentResult)await controller.Download(42, CancellationToken.None);
            Assert.That(download.ContentType, Is.EqualTo("application/pdf"));
            Assert.That(download.FileDownloadName, Is.EqualTo("comprovante-42.pdf"));
            Assert.That(Encoding.ASCII.GetString(download.FileContents, 0, 5), Is.EqualTo("%PDF-"));
        }
        finally
        {
            await bus.StopAsync();
        }
    }
}