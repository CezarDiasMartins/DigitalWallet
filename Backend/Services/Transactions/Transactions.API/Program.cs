using Microsoft.EntityFrameworkCore;
using Transactions.API.Middleware;
using Transactions.Application.Services;
using Transactions.Application.Interfaces;
using Transactions.Infrastructure;
using Transactions.Infrastructure.Clients;
using Transactions.Infrastructure.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHttpClient<ICategoryServiceClient, CategoryServiceClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:Categories"]!);
    client.Timeout = TimeSpan.FromSeconds(5);
});

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TransactionsDbContext>();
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