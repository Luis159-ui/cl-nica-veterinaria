using Microsoft.EntityFrameworkCore;
using PetCareService.Domain.Repositories;
using System.Linq.Expressions;

namespace PetCareService.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
 private readonly DbContext _context;
 private readonly DbSet<T> _dbSet;

 public GenericRepository(DbContext context)
 {
 _context = context;
 _dbSet = _context.Set<T>();
 }

 public IQueryable<T> Query() => _dbSet.AsQueryable();

 public async Task<T?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
 => await _dbSet.FindAsync(new object?[] { id }, cancellationToken);

 public async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
 => await _dbSet.AsNoTracking().ToListAsync(cancellationToken);

 public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
 => await _dbSet.AsNoTracking().Where(predicate).ToListAsync(cancellationToken);

 public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
 => await _dbSet.AddAsync(entity, cancellationToken);

 public async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
 => await _dbSet.AddRangeAsync(entities, cancellationToken);

 public void Update(T entity) => _dbSet.Update(entity);
 public void Remove(T entity) => _dbSet.Remove(entity);
 public void RemoveRange(IEnumerable<T> entities) => _dbSet.RemoveRange(entities);

 public async Task<int> DeleteWhereAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
 {
 var items = await _dbSet.Where(predicate).ToListAsync(cancellationToken);
 if (items.Count == 0) return 0;
 _dbSet.RemoveRange(items);
 return items.Count;
 }
}
