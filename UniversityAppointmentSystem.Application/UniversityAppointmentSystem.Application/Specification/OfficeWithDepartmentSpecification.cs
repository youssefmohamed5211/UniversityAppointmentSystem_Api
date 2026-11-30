using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.DTOs.OfficesDTOs;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Specification
{
    public class OfficeWithDepartmentSpecification:BaseSpecification<Office,int>  
    {
        public OfficeWithDepartmentSpecification(OfficeQueryParam p)
        {
            AddCondition(o =>(!p.DepartmentId.HasValue || o.DepartmentId == p.DepartmentId) &&
         (!p.IsActive.HasValue || o.IsActive == p.IsActive)&&
            (string.IsNullOrWhiteSpace(p.Search) ||
             o.Number.Contains(p.Search) ||
             o.Location.Contains(p.Search)));
            Addinclude(o => o.Department);
            Orderby(o => o.Number);
        }
        public OfficeWithDepartmentSpecification(int id)
        {
            AddCondition(o=>o.Id==id);
            Addinclude(o => o.Department);
        }
    }
}
