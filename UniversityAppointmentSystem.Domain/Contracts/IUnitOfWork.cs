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

        // Runs the work in one transaction; callers using the same resource name wait for each other
        Task<T> ExecuteLockedAsync<T>(IReadOnlyList<string> resources, Func<Task<T>> work);
    }
}
