using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;

namespace Talabat.Core.Specification
{
    public class BaseSpecification<T> : ISpecification<T> where T : BaseEntities
    {
        public Expression<Func<T, bool>> Criteria { get; set; } = null;
        public List<Expression<Func<T, object>>> Includes { get; set; } = new List<Expression<Func<T, object>>>();
        public Expression<Func<T, object>> OrderBy { get ; set ; }
        public Expression<Func<T, object>> OrderByDesc { get ; set ; }
        public int Take { get; set; }
        public int Skip { get ; set; }
        public bool ISpaginationEnable { get ; set ; }

        public BaseSpecification()
        {
            
        }


        public BaseSpecification(Expression<Func<T, bool>> CriteriaExpression)
        {
            Criteria = CriteriaExpression;

        }

        public void AddOrderBy(Expression<Func<T, object>> AddOrderByExpression) 
        {
            OrderBy=AddOrderByExpression;
        }

        public void AddOrderByDesc(Expression<Func<T, object>> AddOrderByDescExpression)
        {
            OrderByDesc = AddOrderByDescExpression;
        }

        public void ApplyPagination( int skip ,int take )
        {
            ISpaginationEnable=true;
            Skip=skip;
            Take=take;    
        }


    }
}
