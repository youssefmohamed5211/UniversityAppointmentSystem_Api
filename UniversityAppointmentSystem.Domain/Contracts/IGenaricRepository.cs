using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Common;

namespace UniversityAppointmentSystem.Domain.Contracts
{
    public interface IGenaricRepository<TEntity,TKey> where TEntity : BaseEntity<TKey>, new()
    {
        void add(TEntity entity);
        void udpate(TEntity entity);
        void delete(TEntity entity);
        Task<IReadOnlyList<TEntity>> GetAllAsync();
        Task<TEntity?> GetByIdAsync(TKey id);
        Task<bool> AnyAsync(Expression<Func<TEntity,bool>>predicate);

        Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecification<TEntity,TKey> spec);
        Task<TEntity?> GetByIdAsync(ISpecification<TEntity,TKey>spec);


    }
}
