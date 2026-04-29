
using Domain.Primitives.DomainAbstractions;

namespace Madladelax.Domain.Enums;

public sealed class BetType : SmartEnumeration<BetType>
{
    public static readonly BetType MatchResult = new(nameof(MatchResult), 100);
    
    // Ставки на матчи в серии
    public static readonly BetType Match1Winner = new(nameof(Match1Winner), 101);
    public static readonly BetType Match2Winner = new(nameof(Match2Winner), 102);
    public static readonly BetType Match3Winner = new(nameof(Match3Winner), 103);
    public static readonly BetType Match4Winner = new(nameof(Match4Winner), 104);
    public static readonly BetType Match5Winner = new(nameof(Match5Winner), 105);

    // Форы по раундам (CS)
    public static readonly BetType Handicap2_5 = new(nameof(Handicap2_5), 225);
    public static readonly BetType Handicap3_5 = new(nameof(Handicap3_5), 235);
    public static readonly BetType Handicap4_5 = new(nameof(Handicap4_5), 245);
    public static readonly BetType Handicap5_5 = new(nameof(Handicap5_5), 255);
    public static readonly BetType Handicap6_5 = new(nameof(Handicap6_5), 265);
    public static readonly BetType Handicap7_5 = new(nameof(Handicap7_5), 275);

    // Первый 5 убийств (LOL)
    public static readonly BetType First5Kills = new(nameof(First5Kills), 405);

    private BetType(string name, int value) : base(name, value){ }
}
