
namespace Madladelax.Application.Services;

public interface IAuditExclusionRegistry
{
    //public void MarkForHardDelete(object entity);
    public bool ShouldAuditExclusion(object entity);
}
