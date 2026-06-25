
using Domain.Primitives.EntityTemplates;

namespace Madladelax.Domain.Betting.MemberPrediction;

public sealed class MemberPrediction : DomainAuditableEntity
{
    public string Name { get; private set; }
    public int UId { get; private set; }
    public string Head { get; private set; }
}
