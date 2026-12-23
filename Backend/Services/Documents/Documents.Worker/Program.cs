using Documents.Shared;
using Documents.Worker;
using MassTransit;
using QuestPDF.Infrastructure;

QuestPDF.Settings.License = LicenseType.Community;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddReceipts(builder.Configuration, bus =>
{
    bus.AddConsumer<Worker>().Endpoint(endpoint => endpoint.Name = GenerateReceipt.Queue);
});

await builder.Build().RunAsync();