
using Madladelax.BackgroundJobs.Parsing.Core;
using Madladelax.Domain.Enums;

namespace Madladelax.BackgroundJobs.Parsing;

internal class BetTypeResolver
{
    public static BetType? Resolve(SubMatchDto sub)
    {
        return (sub.Type, sub.Map) switch
        {
            // ── Победитель серии ─────────────────────────────────────────────
            (2, 0) when sub.OfferScore is null or 0.0 && IsNoHandicap(sub)
                => BetType.MatchResult,

            // ── Победитель карты (type=8, без форы) ──────────────────────────
            (8, 1) when IsNoHandicap(sub) => BetType.Match1Winner,
            (8, 2) when IsNoHandicap(sub) => BetType.Match2Winner,
            (8, 3) when IsNoHandicap(sub) => BetType.Match3Winner,
            (8, 4) when IsNoHandicap(sub) => BetType.Match4Winner,
            (8, 5) when IsNoHandicap(sub) => BetType.Match5Winner,

            // ── Форы по раундам (type=6) И фора к победителю карты (type=8 с офером)
            //    Оба типа с одинаковым offerScore → один BetType ────────────────
            (6 or 8, _) when sub.OfferScore is 2.5 => BetType.Handicap2_5,
            (6 or 8, _) when sub.OfferScore is 3.5 => BetType.Handicap3_5,
            (6 or 8, _) when sub.OfferScore is 4.5 => BetType.Handicap4_5,
            (6 or 8, _) when sub.OfferScore is 5.5 => BetType.Handicap5_5,
            (6 or 8, _) when sub.OfferScore is 6.5 => BetType.Handicap6_5,
            (6 or 8, _) when sub.OfferScore is 7.5 => BetType.Handicap7_5,

            // ── type=6 с offerScore=0 — прямой победитель по раундам ──────────
            // Не поддерживается в BetType, явно скипаем чтобы не шумело в логах.
            (6, _) when sub.OfferScore is null or 0.0 => null,

            // ── Over/Under (type=12) — не в BetType пока ─────────────────────
            (12, _) => null,

            _ => null
        };
    }

    private static bool IsNoHandicap(SubMatchDto sub) =>
        sub.OfferScore is null or 0.0 &&
        sub.OfferTeam is null or 0;
}
