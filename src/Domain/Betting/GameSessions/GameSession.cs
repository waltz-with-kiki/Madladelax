using Domain.Primitives.EntityTemplates;
using Madladelax.Domain.Catalogs;
using Madladelax.Domain.Enums;

namespace Madladelax.Domain.Betting.GameSessions;

public sealed class GameSession : DomainAuditableEntity
{
    public Guid TournamentId { get; private set; }
    public Guid TeamAId { get; private set; }
    public Guid TeamBId { get; private set; }
    public Discipline Discipline { get; private set; }
    public Tier Tier { get; private set; }
    public DateTimeOffset? StartTime { get; private set; }
    public string? ExternalId { get; private set; }

    private GameSession(Guid tournamentId, Guid teamAId, Guid teamBId, Discipline discipline, DateTimeOffset? startTime, string? externalId)
    {
        TournamentId = tournamentId;
        TeamAId = teamAId;
        TeamBId = teamBId;
        Tier = Tier.Empty;
        Discipline = discipline;
        StartTime = startTime;
        ExternalId = externalId;
    }

    public static GameSession Create(Guid tournamentId, Guid teamAId,
        Guid teamBId, Discipline discipline,
        DateTimeOffset? startTime,
        string? externalId = null)
        => new GameSession(tournamentId,
            teamAId,
            teamBId,
            discipline,
            startTime,
            externalId);
}
