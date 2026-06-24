
namespace Madladelax.Application.Services;

public interface IDbUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
