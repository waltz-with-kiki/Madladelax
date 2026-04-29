
using Madladelax.BackgroundJobs.Parsing;
using Madladelax.BackgroundJobs.Parsing.Core;
using Madladelax.DAL.Postgres;
using Madladelax.Domain.Betting.BetSessions;
using Madladelax.Domain.Betting.GameSessions;
using Madladelax.Domain.Catalogs.Teams;
using Madladelax.Domain.Catalogs.Tournaments;
using Microsoft.Extensions.Configuration;
using Quartz;
using System.Net;

namespace Madladelax.BackgroundJobs.Jobs;

[DisallowConcurrentExecution]
public sealed class SessionsJob : IJob
{
    private readonly IConfiguration _configuration;
    private readonly MatchParser _parser;
    private readonly ITeamDomainRepository _teamDomainRepository;
    private readonly ITournamentDomainRepository _tournamentDomainRepository;
    private readonly IGameSessionDomainRepository _gameSessionDomainRepository;
    private readonly IBetSessionDomainRepository _betSessionDomainRepository;
    private readonly AppContextPostgres _dbContext;
    public SessionsJob(IConfiguration configuration,
        MatchParser parser,
        ITeamDomainRepository teamDomainRepository,
        ITournamentDomainRepository tournamentDomainRepository,
        IGameSessionDomainRepository gameSessionDomainRepository,
        IBetSessionDomainRepository betSessionDomainRepository,
        AppContextPostgres dbContext)
    {
        _configuration = configuration;
        _parser = parser;
        _teamDomainRepository = teamDomainRepository;
        _tournamentDomainRepository = tournamentDomainRepository;
        _gameSessionDomainRepository = gameSessionDomainRepository;
        _betSessionDomainRepository = betSessionDomainRepository;
        _dbContext = dbContext;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        var apiUrl = $"{_configuration["MainDataService:ApiUrl"]}";
        var cookie = $"{_configuration["MainDataService:Cookie"]}";
        var handler = new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.GZip |
                                     DecompressionMethods.Deflate |
                                     DecompressionMethods.Brotli
        };

        using var client = new HttpClient(handler);
        client.DefaultRequestHeaders.Add("cookie", $"{cookie}");
        client.DefaultRequestHeaders.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/146.0.0.0 Safari/537.36");
        client.DefaultRequestHeaders.Add("accept", "application/json, text/plain, */*");
        client.DefaultRequestHeaders.Add("referer", $"{apiUrl}/en/match/");
        client.DefaultRequestHeaders.Add("accept-language", "ru,ru-RU;q=0.9,en-US;q=0.8,en;q=0.7");

        var url = $"{apiUrl}/api/match/list.do?status=run&game=all&rows=10&page=1&lang=en";

        var response = await client.GetAsync(url);
        var json = await response.Content.ReadAsStringAsync();

        var parsed = _parser.ParseJson(json);
        Console.WriteLine(json);

        foreach (var match in parsed)
            await PersistMatch(match, context.CancellationToken);
    }

    private async Task PersistMatch(ParsedMatch match, CancellationToken ct)
    {
        // ── GameSession ─────────────────────────────────────────────────────
        var gameSession = await _gameSessionDomainRepository.FindByExternalIdAsync(match.Game.ExternalId, ct);
        if(gameSession == null)
        {
            var tournament = await _tournamentDomainRepository.FindByExternalIdAsync(match.Tournament.ExternalId, ct)
                 ?? MatchDomainMapper.ToTournament(match);
            _tournamentDomainRepository.Add(tournament);

            var teamA = await _teamDomainRepository.FindByExternalIdAsync(match.TeamA.ExternalId, ct)
            ?? MatchDomainMapper.ToTeam(match.TeamA);
            var teamB = await _teamDomainRepository.FindByExternalIdAsync(match.TeamB.ExternalId, ct)
                        ?? MatchDomainMapper.ToTeam(match.TeamB);

            _teamDomainRepository.Add(teamA);
            _teamDomainRepository.Add(teamB);

            gameSession = MatchDomainMapper.ToGameSession(match, tournament.Id, teamA.Id, teamB.Id);
            _gameSessionDomainRepository.Add(gameSession);
        }

        // ── BetSessions ─────────────────────────────────────────────────────
        var existingExtIds = await _betSessionDomainRepository.GetExternalIdsByGameAsync(gameSession.Id, ct);

        var newBets = match.Bets
            .Where(b => !existingExtIds.Contains(b.ExternalId))
            .Select(b => BetSession.Create(
                gameSessionId: gameSession.Id,
                type: b.Type,
                externalId: b.ExternalId
            ))
            .ToList();

        if (newBets.Count > 0)
            foreach (var bet in newBets)
            {
                _betSessionDomainRepository.Add(bet);
            }

        await _dbContext.SaveChangesAsync(ct);
    }

}


