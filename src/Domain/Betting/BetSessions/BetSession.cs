
using Domain.Primitives.EntityTemplates;
using Madladelax.Domain.Enums;

namespace Madladelax.Domain.Betting.BetSessions;

public sealed class BetSession : DomainEntity
{
    public Guid GameSessionId { get; private set; }
    public BetType Type { get; private set; }
    public int ExternalId { get; private set; }
    public bool IsLive { get; private set; }
    private BetSession(Guid gameSessionId, BetType type, int externalId)
    {
        GameSessionId = gameSessionId;
        Type = type;
        ExternalId = externalId;
        IsLive = false;
    }

    public static BetSession Create(Guid gameSessionId, BetType type, int externalId)
        => new BetSession(gameSessionId, type, externalId);

    public void LiveNow()
    {
        IsLive = true;
    }
}
