using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.DTOs.StudentDTOs;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Specification
{
    public class StudentSpecification : BaseSpecification<Student, int>
    {
        public StudentSpecification(StudentQueryParam param)
        {
            AddCondition(s =>
             (!param.IsActive.HasValue || s.IsActive == param.IsActive.Value) &&
             (string.IsNullOrEmpty(param.AcademicLevel) || s.AcademicLevel == param.AcademicLevel) &&
             (string.IsNullOrEmpty(param.Search) ||
                 (s.FirstName != null && s.FirstName.Contains(param.Search)) ||
                 (s.LastName != null && s.LastName.Contains(param.Search))));

            switch (param.Sort?.ToLower())
            {
                case "gpa":
                    Orderby(s => s.GPA);
                    break;
                case "gpadesc":
                    OrderbyDesc(s => s.GPA);
                    break;
                default:
                    Orderby(s => s.Id);      // لو ما بعتش Sort
                    break;
            }
        }
    }
}
    
