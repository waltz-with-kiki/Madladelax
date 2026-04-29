
using Domain.Primitives.DomainAbstractions;

namespace Madladelax.Domain.Enums;

public sealed class Tier : SmartEnumeration<Tier>
{
    public static readonly Tier S = new (nameof(S), 100);
    public static readonly Tier A = new(nameof(A), 200);
    public static readonly Tier B = new(nameof(B), 300);
    public static readonly Tier Junk = new(nameof(Junk), 400);
    public static readonly Tier Empty = new(nameof(Empty), 500);
    private Tier(string name, int value) : base(name, value) { }
}
