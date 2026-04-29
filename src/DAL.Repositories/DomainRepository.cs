
using Domain.Primitives.EntityAnnotations;
using Madladelax.DAL.Postgres;
using Madladelax.Domain.Primitives.DomainAbstractions;
using Madladelax.Domain.Primitives.EntityAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Madladelax.DAL.Repositories;

internal abstract class DomainRepository<TEntity> : IDomainRepository<TEntity> where TEntity : class, IEntity
{
    protected readonly AppContextPostgres _dbContext;
    protected readonly TimeProvider _timeProvider;
    protected readonly DbSet<TEntity> _dbSet;
    protected DomainRepository(AppContextPostgres dbContext, TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _timeProvider = timeProvider;
        _dbSet = dbContext.Set<TEntity>();
    }

    public Guid Add(TEntity entity)
    {
        _dbSet.Entry(entity).State = EntityState.Added;
        return entity.Id;
    }

    public async Task<Guid> AddAsync(TEntity entity, CancellationToken cancellationToken)
    {
        _dbSet.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    public void DeleteById(Guid id)
    {
        var entity = _dbSet.ById(id).First();
        _dbContext.Entry(entity).State = EntityState.Deleted;
    }

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken)
    {
        IQueryable<TEntity> query = _dbSet;

        if (typeof(IAuditableEntity).IsAssignableFrom(typeof(TEntity)))
        {
            query = query.Where(e => ((IAuditableEntity)e).DeletedAt == null);
        }

        var items = await query.ToListAsync(cancellationToken);

        return items;
    }

    public virtual async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        await _dbSet.ById(id).FirstOrDefaultAsync(cancellationToken);

    public void Update(TEntity entity) => _dbContext.Entry(entity).State = EntityState.Modified;
}
