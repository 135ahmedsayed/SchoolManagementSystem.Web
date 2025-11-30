using System.Linq.Expressions;
using Domain.Contract;
using Domain.Models.SchoolEntity;

namespace Services.Specifications;
public abstract class BaseSpecifications<TEntity, Tkey> : ISpecifications<TEntity, Tkey>
    where TEntity : BaseEntity<Tkey>
{
    public BaseSpecifications()
    {
    }
    // where
    protected BaseSpecifications(Expression<Func<TEntity, bool>> expression)
    {
        WhereExpression = expression;
    }
    public Expression<Func<TEntity, bool>> WhereExpression { get; private set; }

    //include
    public List<Expression<Func<TEntity, object>>> Includes { get; } = new();
    protected void AddIncludes(Expression<Func<TEntity, object>> expression)
    {
        Includes.Add(expression);
    }
    
    //OrderBy Asc
    public Expression<Func<TEntity, object>> OrderBy { get; private set; }
    protected void AddOrderBy(Expression<Func<TEntity, object>> expression)
    {
        OrderBy = expression;
    }
    //OrderBy Desc
    public Expression<Func<TEntity, object>> OrderByDescending { get; private set; }
    protected void AddOrderByDescending(Expression<Func<TEntity, object>> expression)
    {
        OrderByDescending = expression;
    }


    //Paging
    //Skip
    //Take
    public int Take { get; private set; }
    public int Skip { get; private set; }
    public bool IsPagingEnabled { get; private set; }
    protected void ApplyPaging(int PageSize, int PageIndex)
    {
        IsPagingEnabled = true;
        Take = PageSize;
        Skip = (PageIndex - 1) * PageSize;
    }

}
