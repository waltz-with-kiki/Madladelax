
using Madladelax.Domain.Catalogs.Teams;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Madladelax.DAL.Postgres.EnityTypeConfiguration.Catalogs;

internal sealed class TeamConfiguration : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        builder.ConfigureBaseEntity();

        builder.HasIndex(entity => entity.Name).IsUnique();

        builder.HasIndex(x => new { x.ExternalId })
            .IsUnique()
            .HasFilter("\"ExternalId\" IS NOT NULL");

        builder.Property(entity => entity.Name).HasMaxLength(DatabaseConstrains.MaxNameLength).IsRequired();
    }
}
