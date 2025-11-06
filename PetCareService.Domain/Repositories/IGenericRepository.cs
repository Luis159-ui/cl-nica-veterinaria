using System.Linq.Expressions;

namespace PetCareService.Domain.Repositories;

public interface IGenericRepository<T> where T : class
{
 IQueryable<T> Query();
 Task<T?> GetByIdAsync(object id, CancellationToken cancellationToken = default);
 Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
 Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
 Task AddAsync(T entity, CancellationToken cancellationToken = default);
 Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);
 void Update(T entity);
 void Remove(T entity);
 void RemoveRange(IEnumerable<T> entities);
 Task<int> DeleteWhereAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
}
