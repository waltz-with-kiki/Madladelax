
using Madladelax.BackgroundJobs.Parsing.Core;
using Madladelax.Domain.Betting.BetSessions;
using Madladelax.Domain.Betting.GameSessions;
using Madladelax.Domain.Catalogs.Teams;
using Madladelax.Domain.Catalogs.Tournaments;

namespace Madladelax.BackgroundJobs.Parsing;

internal static class MatchDomainMapper
{
    public static Tournament ToTournament(ParsedMatch match)
    {
        var t = match.Tournament;
        return Tournament.Create(
            name: t.Name,
            externalId: t.ExternalId
        );
    }

    public static Team ToTeam(TeamInfo info) =>
        Team.Create(
            name: info.Name,
            emblemAddress: info.EmblemAddress,
            externalId: info.ExternalId
        );

    public static GameSession ToGameSession(
        ParsedMatch match,
        Guid tournamentId,
        Guid teamAId,
        Guid teamBId) =>
        GameSession.Create(
            tournamentId: tournamentId,
            teamAId: teamAId,
            teamBId: teamBId,
            discipline: match.Game.Discipline,
            startTime: match.Game.StartTime,
            externalId: match.Game.ExternalId
        );

    public static IReadOnlyList<BetSession> ToBetSessions(
        ParsedMatch match,
        Guid gameSessionId)
    {
        return match.Bets
            .Select(b => BetSession.Create(
                gameSessionId: gameSessionId,
                type: b.Type,
                externalId: b.ExternalId
            ))
            .ToList();
    }
}
