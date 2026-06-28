using E_CommerceProject.Domain.Common;
using E_CommerceProject.Domain.Contracts;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceProject.Infrastructure.Specifications
{
    internal class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> inputQuery, ISpecifications<TEntity, TKey> spec)
    where TEntity : BaseEntity<TKey>
        {
            var query = inputQuery;
            //Conditional filtering based on the specification's criteria
            if (spec.Criteria != null)
            {
                query = query.Where(spec.Criteria);
            }
            //Include related entities based on the specification's include expressions
            if (spec.IncludeExpressions.Any())
            {
                //dbContext.Set<TEntity>().include(Exp)
                query = spec.IncludeExpressions.Aggregate(query, (current, nextExp) => current.Include(nextExp));
            }

            return query;
        }
    }
}
