using Microsoft.EntityFrameworkCore;
using Categories.API.Middleware;
using Categories.Application.Services;
using Categories.Application.Interfaces;
using Categories.Infrastructure;
using Categories.Infrastructure.Clients;
using Categories.Infrastructure.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHttpClient<ITransactionServiceClient, TransactionServiceClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:Transactions"]!);
    client.Timeout = TimeSpan.FromSeconds(5);
});

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CategoriesDbContext>();
    await db.Database.MigrateAsync();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();