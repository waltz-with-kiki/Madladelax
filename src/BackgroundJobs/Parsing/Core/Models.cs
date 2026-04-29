
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Madladelax.BackgroundJobs.Parsing.Core;

public sealed record MatchListResponse(
    [property: JsonPropertyName("code")] int Code,
    [property: JsonPropertyName("datas")] MatchListData Datas
);

public sealed record MatchListData(
    [property: JsonPropertyName("list")] List<MatchItemDto> List
);

public sealed record MatchItemDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("bo")] int Bo,
    [property: JsonPropertyName("end")] bool End,
    [property: JsonPropertyName("mstate")] int Mstate,
    [property: JsonPropertyName("time")] long Time,
    [property: JsonPropertyName("category")] CategoryDto Category,
    [property: JsonPropertyName("league")] LeagueDto League,
    [property: JsonPropertyName("vs1")] TeamSlotDto Vs1,
    [property: JsonPropertyName("vs2")] TeamSlotDto Vs2,
    [property: JsonPropertyName("sublist")] List<SubMatchDto> Sublist
);

public sealed record CategoryDto(
    [property: JsonPropertyName("icon")] string Icon,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("type")] string Type
);

public sealed record LeagueDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("image")] string? Image,
    [property: JsonPropertyName("name")] string Name
);

/// <summary>
/// Используется и на верхнем уровне (vs1/vs2 матча), и внутри sublist.
/// В sublist могут быть Over/Under — тогда Name = "Over" / "Under".
/// </summary>
public sealed record TeamSlotDto(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("image")] string? Image,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("odds")] double? Odds,
    [property: JsonPropertyName("score")] JsonElement? Score,
    [property: JsonPropertyName("support")] double? Support,
    [property: JsonPropertyName("tag")] string? Tag
);

/// <summary>
/// Одна ставочная линия внутри матча.
/// </summary>
/// <param name="Type">
///   2  = победитель (серии или карты),
///   6  = гандикап по раундам (CS2),
///   8  = победитель карты с гандикапом,
///   12 = тотал раундов Over/Under
/// </param>
/// <param name="Map">0 = вся серия, 1-5 = номер карты</param>
/// <param name="OfferScore">Величина гандикапа (null = без форы)</param>
/// <param name="OfferTeam">1 = форе vs1, 2 = форе vs2, 0/null = без форы</param>
/// <param name="TotalScore">Линия тотала (для type=12)</param>
/// <param name="RemainTime">Миллисекунды до открытия ставки (< 0 = уже открыта или истекла)</param>
public sealed record SubMatchDto(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("bo")] int Bo,
    [property: JsonPropertyName("map")] int Map,
    [property: JsonPropertyName("type")] int Type,
    [property: JsonPropertyName("state")] int State,
    [property: JsonPropertyName("time")] long Time,
    [property: JsonPropertyName("remainTime")] long RemainTime,
    [property: JsonPropertyName("canPress")] bool CanPress,
    [property: JsonPropertyName("canChange")] bool CanChange,
    [property: JsonPropertyName("flag")] bool Flag,
    [property: JsonPropertyName("offerScore")] double? OfferScore,
    [property: JsonPropertyName("offerTeam")] int? OfferTeam,
    [property: JsonPropertyName("totalScore")] double? TotalScore,
    [property: JsonPropertyName("note")] string? Note,
    [property: JsonPropertyName("vs1")] TeamSlotDto Vs1,
    [property: JsonPropertyName("vs2")] TeamSlotDto Vs2,
    [property: JsonPropertyName("win")] object? Win,
    [property: JsonPropertyName("winTeam")] object? WinTeam
);

