using System.Linq.Expressions;
using PFM.Backend.Data.Models.Base;

namespace PFM.Backend.DataAccess.Services;

/// <summary>
/// Basic data access operations (insert, update, find, query, delete) for one entity type.
/// Every operation that writes saves its changes to the database immediately.
/// </summary>
/// <typeparam name="T">Entity type.</typeparam>
public interface IBaseService<T> where T : BaseModel
{
    /// <summary>
    /// Inserts a new entity into the database. Automatically sets the CreatedAtUtc and UpdatedAtUtc properties.
    /// Saves changes to the database.
    /// </summary>
    /// <param name="entity">Entity to be inserted.</param>
    /// <param name="cancellationToken">Cancellation token for asynchronous operations.</param>
    /// <exception cref="ArgumentNullException">Entity is null.</exception>
    Task InsertAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves entity changes to the database. Automatically sets the UpdatedAtUtc property.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A <b>tracked</b> entity (loaded by this context without <c>AsNoTracking</c>) is only saved:
    /// the change tracker already knows which properties changed, so only those columns are updated.
    /// </para>
    /// <para>
    /// A <b>detached</b> entity (e.g. created by hand or loaded with <c>AsNoTracking</c>) is attached with
    /// <c>DbSet.Update</c> first. This marks <i>every</i> column as modified, and also every loaded navigation
    /// (e.g. <c>Category</c>), so prefer passing tracked entities.
    /// </para>
    /// </remarks>
    /// <param name="entity">Entity to be updated.</param>
    /// <param name="cancellationToken">Cancellation token for asynchronous operations.</param>
    /// <exception cref="ArgumentNullException">Entity is null.</exception>
    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds an entity by its unique identifier. The returned entity is tracked, so it can be modified
    /// and passed to <see cref="UpdateAsync"/>.
    /// </summary>
    /// <param name="id">Identifier of the entity to find.</param>
    /// <param name="cancellationToken">Cancellation token for asynchronous operations.</param>
    /// <returns>Found entity or null if not found.</returns>
    Task<T?> FindAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Builds a query for entities that match the specified predicate. Nothing is loaded until the query
    /// is executed, e.g. with <c>ToListAsync</c>, so callers can add further filters, sorting or
    /// <c>AsNoTracking</c> first.
    /// </summary>
    /// <param name="predicate">Filter predicate; null returns all entities.</param>
    /// <param name="includes">Navigation properties to include in the query.</param>
    /// <returns>Queryable collection of entities.</returns>
    IQueryable<T> Select(Expression<Func<T, bool>>? predicate = null,
        params Expression<Func<T, object>>[]? includes);

    /// <summary>
    /// Deletes an entity by its unique identifier. Does nothing if the entity does not exist.
    /// </summary>
    /// <param name="id">Identifier of the entity to delete.</param>
    /// <param name="cancellationToken">Cancellation token for asynchronous operations.</param>
    /// <returns><c>true</c> if the entity was deleted, <c>false</c> if it was not found.</returns>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
