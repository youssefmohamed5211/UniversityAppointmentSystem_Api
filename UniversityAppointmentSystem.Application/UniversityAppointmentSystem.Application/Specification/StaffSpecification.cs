using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityAppointmentSystem.Application.DTOs.StaffDTOs;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.Application.Specification
{
    public class StaffSpecification:BaseSpecification<Staff,int>
    {
        // GetAll: فلاتر + ترتيب
        public StaffSpecification(StaffQueryParam param)
        {
            AddCondition(s =>
                (!param.DepartmentId.HasValue || s.Office.DepartmentId == param.DepartmentId.Value) &&
                (!param.OfficeId.HasValue || s.OfficeId == param.OfficeId.Value) &&
                (!param.Position.HasValue || s.Role == param.Position.Value) &&
                (!param.IsActive.HasValue || s.IsActive == param.IsActive.Value) &&
                (string.IsNullOrEmpty(param.Search) ||
                    (s.FirstName != null && s.FirstName.Contains(param.Search)) ||
                    (s.LastName != null && s.LastName.Contains(param.Search))));

            // عشان OfficeNumber و DepartmentName في الـ DTO
            Addinclude(s => s.Office.Department);

            switch (param.Sort?.ToLower())
            {
                case "namedesc":
                    OrderbyDesc(s => s.FirstName!);
                    break;
                case "hireddate":
                    Orderby(s => s.HiredDate);
                    break;
                case "hireddatedesc":
                    OrderbyDesc(s => s.HiredDate);
                    break;
                default:
                    Orderby(s => s.FirstName!);
                    break;
            }
        }

        // GetById: دكتور واحد بالمكتب والقسم
        public StaffSpecification(int staffId)
        {
            AddCondition(s => s.Id == staffId);
            Addinclude(s => s.Office.Department);
        }
    }
}
