using Domain.Contracts;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence
{
    static class SpecificationEvaluator
    {

        public static IQueryable<TEntity> GetQuery<TEntity,Tkey>(
            IQueryable<TEntity> inputQuery,
            ISpecification<TEntity,Tkey> specification) 
            where TEntity : BaseEntity<Tkey>
        {


            var query = inputQuery;   

            if (specification.Criteria is not null)
             
                query= query.Where(specification.Criteria);
            if (specification.OrderBy is not null)
            {

                query = query.OrderBy(specification.OrderBy);
            }
            else if (specification.OrderByDescending is not null)
            {
                query = query.OrderByDescending(specification.OrderByDescending);
            }

            if (specification.IsPagination)
                query = query.Skip(specification.Skip).Take(specification.Take);

                query = specification.IncludeExpressions.Aggregate(query, (currentQuery, includeExpression) => currentQuery.Include(includeExpression));


            return query;

        }
     



    }
}
