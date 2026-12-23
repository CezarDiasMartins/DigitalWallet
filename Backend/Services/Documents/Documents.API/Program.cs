using Documents.API.Receipts;
using Documents.Shared;
using FluentValidation;
using MassTransit;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddMediatR(config => config.RegisterServicesFromAssemblyContaining<RequestReceiptCommand>());
builder.Services.AddValidatorsFromAssemblyContaining<RequestReceiptCommandValidator>();
builder.Services.AddReceipts(builder.Configuration, bus =>
{
    bus.AddRequestClient<GenerateReceipt>(new Uri($"queue:{GenerateReceipt.Queue}"), RequestTimeout.After(s: 15));
});

foreach (var service in new[] { "Transactions", "Categories" })
{
    builder.Services.AddHttpClient(service, client =>
    {
        client.BaseAddress = new Uri(builder.Configuration[$"Services:{service}"]!);
        client.Timeout = TimeSpan.FromSeconds(5);
    });
}

var app = builder.Build();
if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.MapControllers();
app.Run();