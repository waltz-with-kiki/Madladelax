
using Madladelax.Domain.Enums;

namespace Madladelax.BackgroundJobs.Parsing.Core;

public sealed class ParsedMatch
{
    public required TournamentInfo Tournament { get; init; }
    public required TeamInfo TeamA { get; init; }
    public required TeamInfo TeamB { get; init; }
    public required GameInfo Game { get; init; }

    /// <summary>Только ставки, попавшие в окно "открывается через ≤10 минут".</summary>
    public required IReadOnlyList<BetInfo> Bets { get; init; }
}

public sealed class TournamentInfo
{
    public required string ExternalId { get; init; }
    public required string Name { get; init; }
}

public sealed class TeamInfo
{
    public required string ExternalId { get; init; }
    public required string Name { get; init; }
    public string? EmblemAddress { get; init; }
}

public sealed class GameInfo
{
    public required string ExternalId { get; init; }
    public required string TeamAExtId { get; init; }
    public required string TeamBExtId { get; init; }
    public required string TournExtId { get; init; }
    public required Discipline Discipline { get; init; }
    public required DateTimeOffset StartTime { get; init; }
    public required int BestOf { get; init; }
}

public sealed class BetInfo
{
    public required string ExternalId { get; init; }
    public required string GameExtId { get; init; }
    public required BetType Type { get; init; }
    public required DateTimeOffset OpenTime { get; init; }
    public required long RemainTimeMs { get; init; }

    /// <summary>Шансы на победу vs1 (логарифмические/decimal).</summary>
    public double? OddsVs1 { get; init; }
    public double? OddsVs2 { get; init; }

    /// <summary>Величина форы, если тип ставки подразумевает гандикап.</summary>
    public double? HandicapValue { get; init; }
    /// <summary>1 = форa на TeamA, 2 = форa на TeamB.</summary>
    public int? HandicapTeam { get; init; }
    /// <summary>Линия тотала для Over/Under.</summary>
    public double? TotalLine { get; init; }
}
