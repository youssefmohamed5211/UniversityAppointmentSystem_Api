using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities.Common;
using UniversityAppointmentSystem.infrastructure.Data.Contexts;

namespace UniversityAppointmentSystem.infrastructure.Repository
{
    internal class GenaricRepository<TEntity, Tkey> : IGenaricRepository<TEntity, Tkey> where TEntity: BaseEntity<Tkey>, new()
    {
        private readonly UniversityAppointmentDbContext _dbContext;

        public GenaricRepository(UniversityAppointmentDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void add(TEntity entity)
        {
            _dbContext.Set<TEntity>().Add(entity);
        }

        public void delete(TEntity entity)
        {
            _dbContext.Set<TEntity>().Remove(entity);
        }
        public void udpate(TEntity entity)
        {
            _dbContext.Set<TEntity>().Update(entity);
        }

        public async Task<IReadOnlyList<TEntity>> GetAllAsync()
        {
            return await _dbContext.Set<TEntity>().ToListAsync();
        }

        public async Task<TEntity?> GetById(Tkey id)
        {
            return await _dbContext.Set<TEntity>().FindAsync(id);
        }

    }
}
