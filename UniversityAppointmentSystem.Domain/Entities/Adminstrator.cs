using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Domain.Entities
{
    public class Adminstrator : User
    {
        public DateTime? LastLoginAt { get; set; }
    }
}
