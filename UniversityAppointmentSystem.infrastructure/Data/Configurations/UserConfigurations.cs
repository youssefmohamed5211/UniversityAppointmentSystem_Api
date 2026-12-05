using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UniversityAppointmentSystem.Domain.Entities;
using UniversityAppointmentSystem.infrastructure.Identity;

namespace UniversityAppointmentSystem.infrastructure.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");   // اسم الجدول يفضل Users رغم إن الـ DbSet اسمه UserProfiles

            builder.HasOne<ApplicationUser>()
                   .WithOne()
                   .HasForeignKey<User>(u => u.IdentityUserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(u => u.IdentityUserId).IsUnique();

            builder.HasDiscriminator<string>("UserType")   // اسم العمود: UserType، ونوعه string
            .HasValue<Student>("Student")           // لو الصف Student اكتب "Student"
            .HasValue<Staff>("Staff")               // لو Staff اكتب "Staff"
            .HasValue<Adminstrator>("Admin");       // لو Adminstrator اكتب "Admin"

            builder.Property(u => u.FirstName).HasMaxLength(50);
            builder.Property(u => u.LastName).HasMaxLength(50);
            builder.Property(u => u.Photo).HasMaxLength(500);
        }
    }

}
