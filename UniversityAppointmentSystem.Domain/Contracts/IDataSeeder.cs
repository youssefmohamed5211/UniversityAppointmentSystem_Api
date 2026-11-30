using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityAppointmentSystem.Domain.Contracts
{
    public interface IDataSeeder
    {
        public Task SeedDataAsync();
    }
}
