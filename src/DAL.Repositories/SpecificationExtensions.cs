
using Domain.Primitives.EntityAnnotations;

namespace Madladelax.DAL.Repositories;

internal static class SpecificationExtensions
{
    public static IQueryable<TEntity> ById<TEntity>(this IQueryable<TEntity> query, Guid id)
        where TEntity : class, IEntity => query.Where(entity => entity.Id == id);

}
