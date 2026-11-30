using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.infrastructure.Data.Contexts;
using UniversityAppointmentSystem.infrastructure.DataSeeder;
using UniversityAppointmentSystem.infrastructure.Repository;


namespace UniversityAppointmentSystem.infrastructure.Extentions
{
    public static class InfrastructureRegistiration
    {
        public static void AddInfrastructure(this IServiceCollection services,IConfiguration configuration)
        {

            services.AddDbContext<UniversityAppointmentDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            services.AddScoped<IDataSeeder, CatalogDataSeeder>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped(typeof(IGenaricRepository<,>), typeof(GenaricRepository<,>));
            services.AddSingleton<IConnectionMultiplexer>(config =>
            {
                return ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis"));
            });
            services.AddScoped<ISlotReservationRepo, SlotReservationRepo>();
        }
    }
}
