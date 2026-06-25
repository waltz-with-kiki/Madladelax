
using Domain.Primitives.EntityTemplates;

namespace Madladelax.Domain.Betting.Predictions;

public sealed class Prediction : DomainEntity
{
    public Guid BetSituationId { get; set; }
    public Guid MemberPredictionId { get; set; }
    public decimal? Value { get; set; }
    public bool? Team { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
}
