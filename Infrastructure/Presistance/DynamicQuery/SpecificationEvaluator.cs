using Domain.Models.SchoolEntity;

namespace Presistance.DynamicQuery;
internal static class SpecificationEvaluator
{
    // ترجع IQueryable<TEntity> 
    public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> inputQuery
        , ISpecifications<TEntity, TKey> specifications)
        where TEntity : BaseEntity<TKey>
    {
        var query = inputQuery;

        // Validate and apply criteria(Where)
        if (specifications.WhereExpression != null)
            query = query.Where(specifications.WhereExpression);

        // Validate and apply Includes
        if (specifications.Includes != null && specifications.Includes.Count > 0)
        {
            //foreach (var include in specifications.Includes)
            //{
            //    query = query.Include(include);
            //}
            // or
            query = specifications.Includes
                .Aggregate(query, (current, include) => current.Include(include));
        }

        // Validate and apply Sorting
        if (specifications.OrderBy != null)
            query = query.OrderBy(specifications.OrderBy);
        

        if (specifications.OrderByDescending != null)
            query = query.OrderByDescending(specifications.OrderByDescending);
        

        // Validate and Paging
        if (specifications.IsPagingEnabled)
            query = query.Skip(specifications.Skip).Take(specifications.Take);


        return query;
    }
}
