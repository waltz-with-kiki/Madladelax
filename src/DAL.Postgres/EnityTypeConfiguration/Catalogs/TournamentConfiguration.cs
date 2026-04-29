using Madladelax.Domain.Catalogs.Tournaments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Madladelax.DAL.Postgres.EnityTypeConfiguration.Catalogs;

internal sealed class TournamentConfiguration : IEntityTypeConfiguration<Tournament>
{
    public void Configure(EntityTypeBuilder<Tournament> builder)
    {
        builder.ConfigureBaseEntity();

        builder.HasIndex(tour => tour.Name).IsUnique();

        builder.HasIndex(x => new { x.ExternalId })
            .IsUnique()
            .HasFilter("\"ExternalId\" IS NOT NULL");

        builder.Property(entity => entity.Name).HasMaxLength(DatabaseConstrains.MaxNameLength).IsRequired();
    }
}
