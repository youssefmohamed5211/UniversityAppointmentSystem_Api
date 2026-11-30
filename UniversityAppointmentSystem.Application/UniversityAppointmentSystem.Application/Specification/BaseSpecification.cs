using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities.Common;

namespace UniversityAppointmentSystem.Application.Specification
{
    public  class BaseSpecification<TEntity, TKey> : ISpecification<TEntity, TKey> where TEntity : BaseEntity<TKey>,new()
    {
        public ICollection<Expression<Func<TEntity, object>>> IncludeExpressions { get; } = [];

        public Expression<Func<TEntity, bool>>? Condition { get; private set; }

        public Expression<Func<TEntity, object>>? OrderBy { get; private set; }

        public Expression<Func<TEntity, object>>? OrderByDesc { get; private set; }


        protected void AddCondition(Expression<Func<TEntity, bool>> cond)
        {
            Condition = cond;
        }
        protected void Orderby(Expression<Func<TEntity, object>> Order)
        {
            OrderBy = Order;
        }
        protected void OrderbyDesc(Expression<Func<TEntity, object>> Order)
        {
            OrderByDesc = Order;
        }
        protected void Addinclude(Expression<Func<TEntity, object>> Include)
        {
            IncludeExpressions.Add(Include);
        }
    }
}
