using Scalar.AspNetCore;
using Xtramile.API.ErrorHandling;
using Xtramile.Application;
using Xtramile.Infrastructure;
using Xtramile.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddOpenApi();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (!app.Environment.IsDevelopment() && !app.Environment.IsEnvironment("Testing"))
{
    var provider = builder.Configuration["Weather:Provider"] ?? "OpenWeather";
    var apiKey = builder.Configuration["OpenWeather:ApiKey"];

    if (provider.Equals("OpenWeather", StringComparison.OrdinalIgnoreCase)
        && string.IsNullOrWhiteSpace(apiKey))
    {
        throw new InvalidOperationException(
            "OpenWeather:ApiKey must be configured when Weather:Provider is OpenWeather.");
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseExceptionHandler();

if (!app.Environment.IsEnvironment("Testing"))
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();
app.MapControllers();

if (app.Environment.IsDevelopment())
{
    await app.Services.MigrateDatabaseAsync();
}

app.Run();

public partial class Program;
