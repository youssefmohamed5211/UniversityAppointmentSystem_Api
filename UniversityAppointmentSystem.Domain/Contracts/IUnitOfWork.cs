using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Common;

namespace UniversityAppointmentSystem.Domain.Contracts
{
    public interface IUnitOfWork
    {
        public IGenaricRepository<TEntity,TKey> GetRepository<TEntity,TKey>() where TEntity: BaseEntity<TKey>, new();
        Task<int> SaveChangesAsync();
    }
}
