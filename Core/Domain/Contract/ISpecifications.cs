using System.Linq.Expressions;
using Domain.Models.SchoolEntity;

namespace Domain.Contract;
public interface ISpecifications<TEntity , Tkey>
    where TEntity : BaseEntity<Tkey>
{
    // Where 
    public Expression<Func<TEntity, bool>> WhereExpression { get; }

    // Include
    public List<Expression<Func<TEntity, Object>>> Includes{ get; }

    // OrderBy
    Expression<Func<TEntity, object>> OrderBy { get; }

    // OrderByDescending
    Expression<Func<TEntity, object>> OrderByDescending { get; }

    // Paging
    int Take { get; }
    int Skip { get; }
    bool IsPagingEnabled { get; }
}
