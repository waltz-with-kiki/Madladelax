
using Domain.Primitives.DomainAbstractions;

namespace Madladelax.Domain.Authentication.Enums;

public sealed class Role : SmartEnumeration<Role>
{
    public static readonly Role Base = new(nameof(Base), 100);
    public static readonly Role Premium = new(nameof(Premium), 200);
    public static readonly Role Admin = new(nameof(Admin), 741);
    private Role(string name, int value) : base(name, value)
    {
    }
}
