using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Xtramile.Domain.Countries;

namespace Xtramile.Infrastructure.Persistence.Configurations;

public sealed class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.ToTable("Countries");
        builder.HasKey(country => country.Code);
        builder.Property(country => country.Code).HasMaxLength(2).IsRequired();
        builder.Property(country => country.Name).HasMaxLength(100).IsRequired();
    }
}
