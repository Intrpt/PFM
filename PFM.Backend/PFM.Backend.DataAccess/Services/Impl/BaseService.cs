using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PFM.Backend.Data;
using PFM.Backend.Data.Models.Base;

namespace PFM.Backend.DataAccess.Services.Impl;

/// <inheritdoc />
public abstract class BaseService<T>(AppDbContext dbContext) : IBaseService<T> where T : BaseModel
{
    /// <inheritdoc />
    public async Task InsertAsync(T entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);

        entity.CreatedAtUtc = entity.UpdatedAtUtc = DateTime.UtcNow;

        await dbContext.Set<T>().AddAsync(entity, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);

        MarkAsUpdated(entity);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<T?> FindAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Set<T>().FindAsync([id], cancellationToken);
    }

    /// <inheritdoc />
    public IQueryable<T> Select(Expression<Func<T, bool>>? predicate = null,
        params Expression<Func<T, object>>[]? includes)
    {
        var query = dbContext.Set<T>().AsQueryable();

        if (predicate != null)
        {
            query = query.Where(predicate);
        }

        if (includes != null)
        {
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
        }

        return query;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await FindAsync(id, cancellationToken);
        if (entity == null)
        {
            return false;
        }

        dbContext.Set<T>().Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <summary>
    /// Sets UpdatedAtUtc and makes sure the context will save the entity.
    /// Only detached entities are attached with <c>Update</c>, because that marks every column
    /// (and every loaded navigation) as modified. For tracked entities the change tracker already
    /// knows what changed, so only those columns end up in the UPDATE statement.
    /// </summary>
    private void MarkAsUpdated(T entity)
    {
        entity.UpdatedAtUtc = DateTime.UtcNow;

        if (dbContext.Entry(entity).State == EntityState.Detached)
        {
            dbContext.Set<T>().Update(entity);
        }
    }
}
