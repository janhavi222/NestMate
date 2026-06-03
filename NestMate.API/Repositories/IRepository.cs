using System.Linq.Expressions;

namespace NestMate.API.Repositories;

/// <summary>
/// Generic repository interface that defines common database operations.
/// This avoids repeating the same CRUD code for every entity.
/// 
/// WHY USE THIS?
/// - DRY (Don't Repeat Yourself): Write query logic once, reuse for all entities
/// - Testability: Easy to mock for unit testing
/// - Abstraction: Controllers/Services don't need to know about EF Core directly
/// </summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
    Task SaveChangesAsync();
}
