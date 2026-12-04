using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Xtramile.Domain.Cities;

namespace Xtramile.Infrastructure.Persistence.Configurations;

public sealed class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.ToTable("Cities");
        builder.HasKey(city => city.Id);
        builder.Property(city => city.Id).ValueGeneratedNever();
        builder.Property(city => city.Name).HasMaxLength(100).IsRequired();
        builder.Property(city => city.CountryCode).HasMaxLength(2).IsRequired();
        builder.HasIndex(city => city.Name);
        builder.HasIndex(city => new { city.CountryCode, city.Name });
        builder.HasOne(city => city.Country)
            .WithMany()
            .HasForeignKey(city => city.CountryCode)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
