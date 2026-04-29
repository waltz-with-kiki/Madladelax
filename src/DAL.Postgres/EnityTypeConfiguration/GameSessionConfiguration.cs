using Madladelax.Domain.Betting.GameSessions;
using Madladelax.Domain.Catalogs.Teams;
using Madladelax.Domain.Catalogs.Tournaments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Madladelax.DAL.Postgres.EnityTypeConfiguration;

internal sealed class GameSessionConfiguration : IEntityTypeConfiguration<GameSession>
{
    public void Configure(EntityTypeBuilder<GameSession> builder)
    {
        builder.ConfigureBaseEntity();

        builder.HasIndex(x => new { x.ExternalId })
            .IsUnique()
            .HasFilter("\"ExternalId\" IS NOT NULL");

        builder.HasOne<Tournament>()
            .WithMany()
            .HasForeignKey(x => x.TournamentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Team>()
            .WithMany()
            .HasForeignKey(x => x.TeamAId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.Discipline).ConfigureSmartEnumerationAsEnum();

        builder.Property(x => x.Tier).ConfigureSmartEnumerationAsEnum();
    }
}
