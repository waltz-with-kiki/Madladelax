
using Domain.Primitives.EntityTemplates;

namespace Madladelax.Domain.Betting.Predictions.SkinPredictions;

public sealed class SkinPrediction : DomainEntity
{
    public Guid SkinId { get; private set; }
    public Guid PredictionInd { get; private set; }
}
