using System.Collections.Concurrent;
using Domain.Models.SchoolEntity;
using Presentation.Data;

namespace Presistance.Repositories;
public class UnitOfWork(SchoolDbContext dbContext) : IUnitOfWork
{
    private readonly ConcurrentDictionary<string, object> _repositories = [];

    public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
    => (IGenericRepository<TEntity, TKey>)_repositories
        .GetOrAdd(typeof(TEntity).Name, (_) => new GenericRepository<TEntity, TKey>(dbContext));
    //{
    //    // getname of entity type
    //    //var typeName = typeof(TEntity).Name;
    //    //if (!_repositories.ContainsKey(typeName))
    //    //{
    //    //    _repositories[typeName] = new GenericRepository<TEntity, TKey>(dbContext);
    //    //}
    //    //return (IGenericRepository<TEntity, TKey>)_repositories[typeName]!;
    //}

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    => await dbContext.SaveChangesAsync(cancellationToken);
}
