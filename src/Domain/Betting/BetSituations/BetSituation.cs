
using Domain.Primitives.EntityTemplates;
using Madladelax.Domain.Enums;

namespace Madladelax.Domain.Betting.BetSituations;

public sealed class BetSituation : DomainAuditableEntity
{
    public Guid BetSessionId { get; private set; }
    public double TeamARate { get; private set; }
    public double TeamBRate { get; private set; }
}
