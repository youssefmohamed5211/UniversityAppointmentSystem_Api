using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

//using Microsoft.EntityFrameworkCore.Storage;
using StackExchange.Redis;
using UniversityAppointmentSystem.Domain.Contracts;
using UniversityAppointmentSystem.Domain.Entities;
using UniversityAppointmentSystem.Domain.Entities.CacheModels;

namespace UniversityAppointmentSystem.infrastructure.Repository
{
    public class SlotReservationRepo : ISlotReservationRepo
    {
        private readonly IDatabase _database;

        public SlotReservationRepo(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }

        public async Task<bool> DeleteReverseAsync(int timeslotid)
        {
           return await _database.KeyDeleteAsync(timeslotid.ToString());
        }

        public async Task<SlotReservation?> GetReservationAsync(int timeslotid)
        {
            var reservation = await _database.StringGetAsync(timeslotid.ToString());
            return reservation.IsNullOrEmpty ? null : JsonSerializer.Deserialize<SlotReservation?>(reservation!);
        }

        public async Task<bool> TryReserveAsync(SlotReservation reservation,TimeSpan? TTL=null)
        {
            var value = JsonSerializer.Serialize(reservation);
            return await _database.StringSetAsync(reservation.TimeSlotId.ToString(), value,TTL ?? TimeSpan.FromHours(2));
        }


    }
}
