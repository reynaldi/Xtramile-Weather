using Microsoft.EntityFrameworkCore;
using Xtramile.Application.Abstractions.Persistence;
using Xtramile.Domain.Cities;
using Xtramile.Domain.Countries;
using Xtramile.Domain.Notes;
using Xtramile.Infrastructure.Persistence.Seed;

namespace Xtramile.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Country> Countries => Set<Country>();

    public DbSet<City> Cities => Set<City>();

    public DbSet<WeatherNote> WeatherNotes => Set<WeatherNote>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<Country>().HasData(CatalogSeed.Countries);
        modelBuilder.Entity<City>().HasData(CatalogSeed.Cities);
    }
}
