using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Specification;

namespace Talabat.Repository
{
    public static class SpecificationEvaluator <TEntity> where TEntity : BaseEntities
    {

        public static IQueryable<TEntity>GetQuery(IQueryable<TEntity> InputQuery,ISpecification<TEntity> Spec)
        {
            var query = InputQuery;

            if (Spec.Criteria is not null)
               query= query.Where(Spec. Criteria);

           
            if(Spec.OrderBy is not null)
                query= query.OrderBy(Spec. OrderBy);

            else if (Spec.OrderByDesc is not null) 
                query= query.OrderByDescending(Spec. OrderByDesc);


            if(Spec.ISpaginationEnable)
            {
                query= query.Skip(Spec.Skip).Take(Spec.Take);
            }

            query = Spec.Includes.Aggregate(query, (currentQuery, includeExpression) => currentQuery.Include(includeExpression));
            return query;

            


        }
    }
}
