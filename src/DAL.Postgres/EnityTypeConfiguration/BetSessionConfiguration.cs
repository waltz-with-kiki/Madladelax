using Madladelax.Domain.Betting.BetSessions;
using Madladelax.Domain.Betting.GameSessions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Madladelax.DAL.Postgres.EnityTypeConfiguration;

internal sealed class BetSessionConfiguration : IEntityTypeConfiguration<BetSession>
{
    public void Configure(EntityTypeBuilder<BetSession> builder)
    {
        builder.ConfigureBaseEntity();

        builder.HasIndex(entity => new { entity.GameSessionId, entity.Type }).IsUnique();

        builder.HasIndex(x => new { x.ExternalId })
            .IsUnique()
            .HasFilter("\"ExternalId\" IS NOT NULL");

        builder.HasOne<GameSession>()
            .WithMany()
            .HasForeignKey(key => key.GameSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.Type).ConfigureSmartEnumerationAsEnum();
    }
}
