using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities.Common;
using UniversityAppointmentSystem.infrastructure.Data.Contexts;
using UniversityAppointmentSystem.infrastructure.Specifications;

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

        public async Task<TEntity?> GetByIdAsync(Tkey id)
        {
            return await _dbContext.Set<TEntity>().FindAsync(id);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate)
        {
            return await _dbContext.Set<TEntity>().AnyAsync(predicate);
        }

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(ISpecification<TEntity, Tkey> spec)
        {
            return await ApplySpecification(spec).ToListAsync();
        }

        public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity, Tkey> spec)
        {
            return await ApplySpecification(spec).FirstOrDefaultAsync();
        }

        private IQueryable<TEntity> ApplySpecification(ISpecification<TEntity, Tkey> spec)
        {
            return SpecificationEvaluator.CreateQuery<TEntity, Tkey>(_dbContext.Set<TEntity>(), spec);
        }

    }
}
