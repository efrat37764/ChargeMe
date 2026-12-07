using DAL.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly ChargeMeDB chargeMeDB;
        public BookingRepository(ChargeMeDB chargeMeDB)
        {
            this.chargeMeDB = chargeMeDB;
        }

        public async Task<List<Booking>> GetAllAsync()
        {
            return await chargeMeDB.Bookings
                .Include(b => b.User)
                .Include(b => b.ChargingStation)
                .Include(b => b.DeviationReport)
                .ToListAsync();
        }
        public async Task<Booking?> GetByIdAsync(int id)
        {
            return await chargeMeDB.Bookings
                .Include(b => b.User)
                .Include(b => b.ChargingStation)
                .Include(b => b.DeviationReport)
                .FirstOrDefaultAsync(b => b.Id == id);
        }
        public async Task AddAsync(Booking booking)
        {
            chargeMeDB.Bookings.Add(booking);
            await chargeMeDB.SaveChangesAsync();
        }
        public async Task UpdateAsync(Booking booking)
        {
            await chargeMeDB.SaveChangesAsync();
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var booking = await chargeMeDB.Bookings.FindAsync(id);
            
            if (booking == null)
                return false;

            chargeMeDB.Bookings.Remove(booking);
            await chargeMeDB.SaveChangesAsync();
            return true;
        }
    }
}