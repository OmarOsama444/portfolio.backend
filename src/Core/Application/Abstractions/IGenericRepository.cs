using System.Linq.Expressions;

namespace Application.Abstractions;

public interface IGenericRepository<T, TKey> where T : class
{
    Task<T?> GetById(TKey id);
    Task<List<T>> List(Expression<Func<T, bool>>? filter = null, CancellationToken cancellationToken = default);
    Task<T?> FirstOrDefault(Expression<Func<T, bool>> filter, CancellationToken cancellationToken = default);
    Task<bool> Any(Expression<Func<T, bool>> filter, CancellationToken cancellationToken = default);
    void Add(T entity);
    void Remove(T entity);
    void Update(T entity);
}
