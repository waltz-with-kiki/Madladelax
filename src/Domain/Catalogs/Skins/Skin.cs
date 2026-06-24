
using Domain.Primitives.EntityTemplates;
using Madladelax.Domain.Enums;

namespace Madladelax.Domain.Catalogs.Skins;

public sealed class Skin : DomainEntity
{
    public string Name { get; private set; }
    public Discipline Discipline { get; private set; }
    public string Tag { get; private set; }
}
