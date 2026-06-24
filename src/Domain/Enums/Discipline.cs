
using Domain.Primitives.DomainAbstractions;

namespace Madladelax.Domain.Enums;

public sealed class Discipline : SmartEnumeration<Discipline>
{
    public static readonly Discipline Unknown = new(nameof(Unknown), 1);
    public static readonly Discipline CS2 = new(nameof(CS2), 200);
    public static readonly Discipline Dota2 = new(nameof(Dota2), 300);
    public static readonly Discipline LoL = new(nameof(LoL), 400);

    private Discipline(string name, int value) : base(name, value) { }
}
