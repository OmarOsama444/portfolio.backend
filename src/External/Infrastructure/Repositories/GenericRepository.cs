using System.Linq.Expressions;
using Application.Abstractions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class GenericRepository<T, TKey>(AppDbContext context) : IGenericRepository<T, TKey> where T : class
{
    public async Task<T?> GetById(TKey id) => await context.Set<T>().FindAsync(id);

    public Task<List<T>> List(Expression<Func<T, bool>>? filter = null, CancellationToken cancellationToken = default) =>
        (filter is null ? context.Set<T>() : context.Set<T>().Where(filter)).ToListAsync(cancellationToken);

    public Task<T?> FirstOrDefault(Expression<Func<T, bool>> filter, CancellationToken cancellationToken = default) =>
        context.Set<T>().FirstOrDefaultAsync(filter, cancellationToken);

    public Task<bool> Any(Expression<Func<T, bool>> filter, CancellationToken cancellationToken = default) =>
        context.Set<T>().AnyAsync(filter, cancellationToken);

    public void Add(T entity) => context.Set<T>().Add(entity);
    public void Remove(T entity) => context.Set<T>().Remove(entity);
    public void Update(T entity) => context.Set<T>().Update(entity);
}
