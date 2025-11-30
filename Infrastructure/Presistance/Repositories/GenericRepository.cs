using Domain.Contract;
using Domain.Models.SchoolEntity;
using Presentation.Data;
using Presistance.DynamicQuery;

namespace Presistance.Repositories;
public class GenericRepository<TEntity, Tkey>(SchoolDbContext dbContext)
    : IGenericRepository<TEntity, Tkey> 
    where TEntity : BaseEntity<Tkey>
{
    //GetAll
    public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default , bool asNoTracking = false)
    => asNoTracking ? await dbContext.Set<TEntity>().AsNoTracking().ToListAsync(cancellationToken)
                    : await dbContext.Set<TEntity>().ToListAsync(cancellationToken);
    //GetById
    public async Task<TEntity?> GetByIdAsync(Tkey id, CancellationToken cancellationToken = default)
    => await dbContext.Set<TEntity>().FindAsync([id] , cancellationToken);

    //Add
    public async Task AddAsync(TEntity entity)
    => await dbContext.Set<TEntity>().AddAsync(entity);

    //Delete
    public void Delete(TEntity entity)
    => dbContext.Set<TEntity>().Remove(entity);

    public void Update(TEntity entity)
    => dbContext.Set<TEntity>().Update(entity);


    #region Specifications
    public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, Tkey> specifications, CancellationToken cancellationToken = default)
    => await SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), specifications).ToListAsync(cancellationToken);


    public async Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, Tkey> specifications, CancellationToken cancellationToken = default)
    => await SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), specifications).FirstOrDefaultAsync(cancellationToken);

    public async Task<int> CountAsync(ISpecifications<TEntity, Tkey> specifications , CancellationToken cancellationToken = default)
    => await SpecificationEvaluator.CreateQuery(dbContext.Set<TEntity>(), specifications).CountAsync(cancellationToken);

    #endregion
}
