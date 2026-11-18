using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Domain.Contracts
{
    public interface IGenaricRepository<TEntity,TKey>
        //where TEntity : BaseEntity<TKey>, new()
    {
        void add(TEntity entity);
        void udpate(TEntity entity);
        void delete(TEntity entity);
        Task<IReadOnlyList<TEntity>> GetAllAsync();
        Task<TEntity?> GetById(TKey id);


    }
}
