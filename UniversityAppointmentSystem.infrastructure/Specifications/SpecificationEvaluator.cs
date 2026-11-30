using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities.Common;

namespace UniversityAppointmentSystem.infrastructure.Specifications
{
    public static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity,TKey>(IQueryable<TEntity> inputQuery,ISpecification<TEntity,TKey>spec) where TEntity : BaseEntity<TKey>, new()
        {
            var query = inputQuery;
            if (spec != null)
            {
                if (spec.Condition != null)
                {
                    query=query.Where(spec.Condition);
                }
                if (spec.IncludeExpressions.Any())
                {
                    foreach(var item in spec.IncludeExpressions)
                    {
                        query = query.Include(item);
                    }
                }
                if(spec.OrderBy !=null)
                {
                    query=query.OrderBy(spec.OrderBy);
                }
                if(spec.OrderByDesc != null)
                {
                    query=query.OrderByDescending(spec.OrderByDesc);
                }
            }
            return query;
        }
    }

}