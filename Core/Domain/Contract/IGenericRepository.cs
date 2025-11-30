using Domain.Models.SchoolEntity;

namespace Domain.Contract;

public interface IGenericRepository<TEntity,TKey> where TEntity : BaseEntity<TKey>
{
    //GetAll
    Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default ,bool asNoTracking = false );
    //GetByIId
    Task<TEntity?> GetByIdAsync(TKey id , CancellationToken cancellationToken = default);
    //Add
    Task AddAsync(TEntity entity);
    //Update
    void Update(TEntity entity);
    //Delete
    void Delete(TEntity entity);

    #region Specifications
    //GetAll
    Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity , TKey> specifications , CancellationToken cancellationToken = default);
    //GetByIId
    Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> specifications , CancellationToken cancellationToken = default);

    Task<int> CountAsync(ISpecifications<TEntity ,TKey> specifications, CancellationToken cancellationToken = default);
    #endregion
}
