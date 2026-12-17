using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities.Common;
using UniversityAppointmentSystem.infrastructure.Data.Contexts;

namespace UniversityAppointmentSystem.infrastructure.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly UniversityAppointmentDbContext _dbContext;
        private readonly Dictionary<string, object> _repos = new Dictionary<string, object>();

        public UnitOfWork(UniversityAppointmentDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IGenaricRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>, new()
        {
            var typename = typeof(TEntity).Name;
            if(_repos.TryGetValue(typename,out var repo))
            {
                return (IGenaricRepository<TEntity,TKey>)repo;
            }
            else
            {
                var new_repo = new GenaricRepository<TEntity, TKey>(_dbContext);
                _repos[typename] = new_repo;
                return new_repo;
            }
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<T> ExecuteLockedAsync<T>(IReadOnlyList<string> resources, Func<Task<T>> work)
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync();

            foreach (var resource in resources)
            {
                // released automatically when the transaction ends
                await _dbContext.Database.ExecuteSqlInterpolatedAsync($@"
                    DECLARE @result int;
                    EXEC @result = sp_getapplock @Resource = {resource}, @LockMode = 'Exclusive', @LockTimeout = 10000;
                    IF @result < 0 THROW 51000, 'The system is busy, please try again.', 1;");
            }

            var value = await work();
            await transaction.CommitAsync();
            return value;
        }
    }
}
