
using Madladelax.Application.Services;

namespace Madladelax.DAL.Repositories;

internal sealed class AuditExclusionRegistry : IAuditExclusionRegistry
{
    private readonly HashSet<object> _entities = new();

    public void MarkForHardDelete(object entity) => _entities.Add(entity);
    public bool ShouldAuditExclusion(object entity) => _entities.Contains(entity);
}
