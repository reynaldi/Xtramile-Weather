using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Xtramile.Domain.Cities;
using Xtramile.Domain.Notes;

namespace Xtramile.Infrastructure.Persistence.Configurations;

public sealed class WeatherNoteConfiguration : IEntityTypeConfiguration<WeatherNote>
{
    public void Configure(EntityTypeBuilder<WeatherNote> builder)
    {
        builder.ToTable("WeatherNotes");
        builder.HasKey(note => note.Id);
        builder.Property(note => note.Content).HasMaxLength(WeatherNote.MaxContentLength).IsRequired();
        builder.Property(note => note.CreatedAtUtc).IsRequired();
        builder.HasIndex(note => new { note.CityId, note.CreatedAtUtc });
        builder.HasOne<City>()
            .WithMany()
            .HasForeignKey(note => note.CityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
