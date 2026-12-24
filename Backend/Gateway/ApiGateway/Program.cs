var builder = WebApplication.CreateBuilder(args);

var origins = builder.Configuration.GetRequiredSection("Cors:AllowedOrigins").Get<string[]>()!;
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(origins)
    .WithMethods("GET", "POST", "PUT", "DELETE")
    .AllowAnyHeader()
    .WithExposedHeaders("Content-Disposition")));

builder.Services.AddProblemDetails();
builder.Services.AddReverseProxy().LoadFromConfig(builder.Configuration.GetRequiredSection("ReverseProxy"));

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseCors();
app.MapReverseProxy();
app.Run();

public partial class Program;