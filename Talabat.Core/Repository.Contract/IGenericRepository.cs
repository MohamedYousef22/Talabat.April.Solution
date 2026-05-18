using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Specification;

namespace Talabat.Core.Repository.Contract
{
    public interface IGenericRepository<T> where T : BaseEntities
    {
        Task<T?> GetByIdAsync(int id);
        Task<IReadOnlyList<T>> GetAllAsync();


        Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecification<T> Spec);

        Task<T?> GetEntityWithSpecAsync(ISpecification<T> Spec);


        Task<int> GetCountWithSpecAsync(ISpecification<T> Spec);

        Task AddAsync(T entity);

        void UpdateAsync(T entity);
        void DeleteAsync(T entity);

    }
}
