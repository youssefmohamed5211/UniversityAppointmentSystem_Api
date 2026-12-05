using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.DTOs.CoursesDTOs;
using UniversityAppointmentSystem.Domain.Entities;
using UniversityAppointmentSystem.Domain.Entities.Common;

namespace UniversityAppointmentSystem.Application.Specification
{
    public class CourseWithDepartmentSpecification:BaseSpecification<Courses,int>
    {
        public CourseWithDepartmentSpecification(CourseQueryParam param)
        {
            AddCondition(c =>
            (!param.IsActive.HasValue || c.Is_Active == param.IsActive) &&
            (!param.DepartmentId.HasValue || c.DepartmentId == param.DepartmentId) &&
            (string.IsNullOrWhiteSpace(param.Level) || c.Level == param.Level) &&
            (string.IsNullOrWhiteSpace(param.search) ||
            c.Name.Contains(param.search) ||
            c.Code.Contains(param.search)));

            Addinclude(c => c.Department);
            Orderby(c => c.Code);
        }

        public CourseWithDepartmentSpecification(int id)
        {
            AddCondition(c => c.Id == id);  
            Addinclude(c => c.Department);
        }
    }
    }
