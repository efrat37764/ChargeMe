using DAL.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ChargeMeDB chargeMeDB;

        public UserRepository(ChargeMeDB chargeMeDB)
        {
            this.chargeMeDB = chargeMeDB;
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await chargeMeDB.Users
                .Include(u => u.Bookings)
                .Include(u => u.ChargingStations)
                .ToListAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await chargeMeDB.Users
                .Include(u => u.Bookings)
                .Include(u => u.ChargingStations)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await chargeMeDB.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task AddAsync(User user)
        {
            chargeMeDB.Users.Add(user);
            await chargeMeDB.SaveChangesAsync();
        }

        public async Task UpdateAsync(User user)
        {
            await chargeMeDB.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await chargeMeDB.Users.FindAsync(id);
            if (user == null)
                return false;

            chargeMeDB.Users.Remove(user);
            await chargeMeDB.SaveChangesAsync();
            return true;
        }
    }
}
