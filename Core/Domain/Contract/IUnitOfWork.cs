using Domain.Models.SchoolEntity;

namespace Domain.Contract;
public interface IUnitOfWork
{
    //SaveChanges
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    //return Obj from IGenericRepository<TEntity>
    IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>;
}
