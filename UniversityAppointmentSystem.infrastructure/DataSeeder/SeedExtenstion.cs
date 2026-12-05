using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace UniversityAppointmentSystem.infrastructure.DataSeeder
{
    public static class SeedExtenstion
    {
        public static async Task InsertWithIdentityAsync<T>(this DbContext dbContext, IEnumerable<T> items) where T : class
        {
            var entityType = dbContext.Model.FindEntityType(typeof(T))!;
            var table = $"[{entityType.GetSchema() ?? "dbo"}].[{entityType.GetTableName()}]";

            // MeetingAttendees has a composite key with no identity column,
            // and SET IDENTITY_INSERT would throw on it
            var hasIdentity = entityType.FindPrimaryKey()!.Properties
                .Any(p => p.ValueGenerated == ValueGenerated.OnAdd);

            await dbContext.Database.OpenConnectionAsync();
            try
            {
                if (hasIdentity)
                    await dbContext.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT {table} ON");

                dbContext.Set<T>().AddRange(items);
                await dbContext.SaveChangesAsync();          // the missing line
            }
            finally
            {
                if (hasIdentity)
                    await dbContext.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT {table} OFF");

                await dbContext.Database.CloseConnectionAsync();
                dbContext.ChangeTracker.Clear();             // so nothing gets saved again later
            }
        }
    }
}
