
using Madladelax.Domain.Betting.Predictions.SkinPredictions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Madladelax.DAL.Postgres.EnityTypeConfiguration;

internal sealed class SkinPredictionConfiguration : IEntityTypeConfiguration<SkinPrediction>
{
    public void Configure(EntityTypeBuilder<SkinPrediction> builder)
    {
        builder.Property(x => x.SkinId).IsRequired();
        builder.Property(x => x.PredictionInd).IsRequired();
    }
}
