
using Madladelax.BackgroundJobs.Parsing.Core;
using Madladelax.Domain.Enums;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Madladelax.BackgroundJobs.Parsing;

public sealed class MatchParser
{
    /// <summary>10 минут в миллисекундах.</summary>
    private const long WindowMs = 1200_000;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly ILogger<MatchParser> _logger;

    public MatchParser(ILogger<MatchParser> logger) => _logger = logger;

    // ──────────────────────────────────────────────────────────────────────────
    // Публичный API
    // ──────────────────────────────────────────────────────────────────────────

    /// <summary>Десериализует JSON и возвращает только актуальные матчи.</summary>
    public IReadOnlyList<ParsedMatch> ParseJson(string json)
    {
        MatchListResponse? response;
        try
        {
            response = JsonSerializer.Deserialize<MatchListResponse>(json, JsonOptions);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Не удалось десериализовать ответ API матчей");
            return [];
        }

        if (response is null || response.Code != 0)
        {
            _logger.LogWarning("API вернул код {Code}", response?.Code);
            return [];
        }

        return response.Datas.List
            .Select(TryParse)
            .OfType<ParsedMatch>()
            .ToList();
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Внутренняя логика
    // ──────────────────────────────────────────────────────────────────────────

    private ParsedMatch? TryParse(MatchItemDto dto)
    {
        // 1. Дисциплина обязана быть известна
        var discipline = ResolveDiscipline(dto.Category.Type);
        if (discipline is null)
        {
            _logger.LogDebug("Неизвестная дисциплина: {Type}, матч {Id} пропущен", dto.Category.Type, dto.Id);
            return null;
        }

        // 2. Собираем ставочные линии в окне
        var bets = dto.Sublist
            .Where(s => IsWithinWindow(s))
            .Select(s => TryMapBet(s, dto.Id.ToString()))
            .OfType<BetInfo>()
            .ToList();

        if (bets.Count == 0)
            return null;

        return new ParsedMatch
        {
            Tournament = new TournamentInfo
            {
                ExternalId = dto.League.Id,
                Name = dto.League.Name,
            },
            TeamA = MapTeam(dto.Vs1),
            TeamB = MapTeam(dto.Vs2),
            Game = new GameInfo
            {
                ExternalId = dto.Id,
                TournExtId = dto.League.Id.ToString(),
                TeamAExtId = dto.Vs1.Id.ToString(),
                TeamBExtId = dto.Vs2.Id.ToString(),
                Discipline = discipline,
                StartTime = DateTimeOffset.FromUnixTimeMilliseconds(dto.Time),
                BestOf = dto.Bo,
            },
            Bets = bets,
        };
    }

    /// <summary>
    /// Линия попадает в окно, если:
    ///   • CanPress = true (сейчас можно принять)
    ///   • RemainTime ≥ 0 и ≤ WindowMs  — открывается в следующие 10 минут
    ///   ИЛИ
    ///   • RemainTime &lt; 0 — уже открыта, но матч ещё идёт (подхватываем live-ставки)
    ///
    /// Скорректируй условие под свою бизнес-логику.
    /// </summary>
    private static bool IsWithinWindow(SubMatchDto sub) =>
        sub.CanPress && sub.RemainTime is >= 0 and <= WindowMs;

    private BetInfo? TryMapBet(SubMatchDto sub, string gameExtId)
    {
        var betType = BetTypeResolver.Resolve(sub);
        if (betType is null)
        {
            _logger.LogDebug(
                "Не удалось определить BetType для sublist {Id} (type={T}, map={M}, offerScore={S})",
                sub.Id, sub.Type, sub.Map, sub.OfferScore);
            return null;
        }

        return new BetInfo
        {
            ExternalId = sub.Id,
            GameExtId = gameExtId,
            Type = betType,
            OpenTime = DateTimeOffset.FromUnixTimeMilliseconds(sub.Time),
            RemainTimeMs = sub.RemainTime,
            OddsVs1 = sub.Vs1.Odds,
            OddsVs2 = sub.Vs2.Odds,
            HandicapValue = sub.OfferScore is 0.0 ? null : sub.OfferScore,
            HandicapTeam = sub.OfferTeam is 0 ? null : sub.OfferTeam,
            TotalLine = sub.TotalScore,
        };
    }

    // ──────────────────────────────────────────────────────────────────────────
    // Вспомогательные методы
    // ──────────────────────────────────────────────────────────────────────────

    private static TeamInfo MapTeam(TeamSlotDto dto) => new()
    {
        ExternalId = dto.Id,
        Name = dto.Name,
        EmblemAddress = dto.Image,
    };

    private static Discipline? ResolveDiscipline(string categoryType) =>
        categoryType.ToLowerInvariant() switch
        {
            "cs2" or "csgo" => Discipline.CS2,
            "lol" => Discipline.LoL,
            "dota2" => Discipline.Dota2,
            _ => null
        };
}
