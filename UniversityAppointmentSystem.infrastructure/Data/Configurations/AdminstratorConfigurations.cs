using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityAppointmentSystem.Domain.Entities;

namespace UniversityAppointmentSystem.infrastructure.Data.Configurations
{
    public class AdminstratorConfiguration : IEntityTypeConfiguration<Adminstrator>
    {
        public void Configure(EntityTypeBuilder<Adminstrator> builder)
        {
            builder.Property(a => a.LastLoginAt).IsRequired(false);
        }
    }

}
