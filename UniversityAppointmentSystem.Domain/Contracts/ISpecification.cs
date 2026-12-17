using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Entities.Common;

namespace UniversityAppointmentSystem.Domain.Contracts
{
    public interface ISpecification<TEntity,TKey>where TEntity:BaseEntity<TKey>,new()
    {
        ICollection<Expression<Func<TEntity, object>>>?IncludeExpressions{ get; }

        Expression<Func<TEntity, bool>>? Condition { get; }
        Expression<Func<TEntity, object>>? OrderBy { get; }
        Expression<Func<TEntity, object>>? OrderByDesc { get; }
    }
}
