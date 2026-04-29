using Madladelax.Domain.Betting.BetSessions;
using Madladelax.Domain.Betting.BetSituations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Madladelax.DAL.Postgres.EnityTypeConfiguration;

internal sealed class BetSituationConfiguration : IEntityTypeConfiguration<BetSituation>
{
    public void Configure(EntityTypeBuilder<BetSituation> builder)
    {
        builder.ConfigureBaseEntity();

        builder.HasOne<BetSession>()
            .WithMany()
            .HasForeignKey(x => x.BetSessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
