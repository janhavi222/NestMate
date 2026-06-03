using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NestMate.API.Data;

namespace NestMate.API.Repositories;

/// <summary>
/// Generic repository implementation using Entity Framework Core.
/// Provides basic CRUD operations for any entity type.
/// 
/// HOW IT WORKS:
/// 1. The DbContext is injected via constructor (Dependency Injection)
/// 2. DbSet<T> gives us access to the table for entity T
/// 3. All operations are async for better performance under load
/// </summary>
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly NestMateDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(NestMateDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.Where(predicate).ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public void Remove(T entity)
    {
        _dbSet.Remove(entity);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
