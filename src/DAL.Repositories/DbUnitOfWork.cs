
using Madladelax.Application.Services;
using Madladelax.Common.Utils;
using Madladelax.DAL.Postgres;
using Madladelax.Domain.Primitives.EntityAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;

namespace Madladelax.DAL.Repositories;

internal sealed class DbUnitOfWork : IDbUnitOfWork
{
    private readonly AppContextPostgres _dbContext;
    private readonly IIdentityProvider _identityProvider;
    private readonly TimeProvider _timeProvider;
    private readonly IAuditExclusionRegistry _auditExclusionRegistry;
    public DbUnitOfWork(AppContextPostgres dbContext,
        IIdentityProvider identityProvider,
        TimeProvider timeProvider,
        IAuditExclusionRegistry auditExclusionRegistry)
    {
        _dbContext = dbContext;
        _identityProvider = identityProvider;
        _timeProvider = timeProvider;
        _auditExclusionRegistry = auditExclusionRegistry;
    }
    public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    => await _dbContext.Database.BeginTransactionAsync(cancellationToken);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var auditableEntries = _dbContext.ChangeTracker
        .Entries<IAuditableEntity>()
        .Where(e => !_auditExclusionRegistry.ShouldAuditExclusion(e.Entity))
        .ToArray();

        if (auditableEntries.Any())
            MarkAuditEntities(auditableEntries);

        return await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private void MarkAuditEntities(EntityEntry<IAuditableEntity>[] auditableEntries)
    {
        var userId = _identityProvider.GetUserId() ?? 
            throw new InvalidOperationException("Пользователь, модифицирующий сущности обязан быть авторизованным");

        foreach (var entry in auditableEntries)
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Property(e => e.CreatedAt).CurrentValue = _timeProvider.GetUtcNow();
                    entry.Property(e => e.CreatedById).CurrentValue = userId;
                    entry.Property(e => e.UpdatedAt).CurrentValue = _timeProvider.GetUtcNow();
                    entry.Property(e => e.UpdatedById).CurrentValue = userId;
                    break;
                case EntityState.Modified:
                    entry.Property(e => e.CreatedAt).IsModified = false;
                    entry.Property(e => e.CreatedById).IsModified = false;
                    entry.Property(e => e.UpdatedAt).CurrentValue = _timeProvider.GetUtcNow();
                    entry.Property(e => e.UpdatedById).CurrentValue = userId;
                    break;
                case EntityState.Deleted:
                    entry.Property(e => e.DeletedAt).CurrentValue = _timeProvider.GetUtcNow();
                    entry.Property(e => e.DeletedById).CurrentValue = userId;
                    entry.State = EntityState.Modified;
                    break;
            }
    }
}
