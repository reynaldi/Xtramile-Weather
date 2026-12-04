using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xtramile.Application.Abstractions.Persistence;
using Xtramile.Application.Abstractions.Weather;
using Xtramile.Infrastructure.Persistence;
using Xtramile.Infrastructure.Persistence.Repositories;
using Xtramile.Infrastructure.Weather;

namespace Xtramile.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? "Data Source=xtramile.db";

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<ICountryRepository, CountryRepository>();
        services.AddScoped<ICityRepository, CityRepository>();
        services.AddScoped<IWeatherNoteRepository, WeatherNoteRepository>();
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<AppDbContext>());

        services.Configure<OpenWeatherOptions>(
            configuration.GetSection(OpenWeatherOptions.SectionName));

        services.AddHttpClient<OpenWeatherService>((provider, client) =>
        {
            var options = provider.GetRequiredService<IOptions<OpenWeatherOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        });

        services.AddScoped<StubWeatherService>();
        services.AddScoped<IWeatherService>(provider =>
        {
            var configuredProvider = provider.GetRequiredService<IConfiguration>()["Weather:Provider"]
                ?? "OpenWeather";

            return configuredProvider.Equals("Stub", StringComparison.OrdinalIgnoreCase)
                ? provider.GetRequiredService<StubWeatherService>()
                : provider.GetRequiredService<OpenWeatherService>();
        });

        return services;
    }
}
