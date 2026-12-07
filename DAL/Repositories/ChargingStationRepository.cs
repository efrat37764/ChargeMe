using DAL.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class ChargingStationRepository : IChargingStationRepository
    {
        private readonly ChargeMeDB chargeMeDB;
        public ChargingStationRepository(ChargeMeDB chargeMeDB)
        {
            this.chargeMeDB = chargeMeDB;
        }

        public async Task<List<ChargingStation>> GetAllAsync()
        {
            return await chargeMeDB.ChargingStations
                .Include(c => c.User)
                .Include(c => c.ConnectorType)
                .Include(c => c.Bookings)
                .ToListAsync();
        }
        public async Task<ChargingStation?> GetByIdAsync(int id)
        {
            return await chargeMeDB.ChargingStations
                .Include(c => c.User)
                .Include(c => c.ConnectorType)
                .Include(c => c.Bookings)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
        public async Task AddAsync(ChargingStation chargingStation)
        {
            chargeMeDB.ChargingStations.Add(chargingStation);
            await chargeMeDB.SaveChangesAsync();
        }
        public async Task UpdateAsync(ChargingStation chargingStation)
        {
            await chargeMeDB.SaveChangesAsync();
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var chargingStation = await chargeMeDB.ChargingStations.FindAsync(id);

            if (chargingStation == null)
                return false;

            chargeMeDB.ChargingStations.Remove(chargingStation);
            await chargeMeDB.SaveChangesAsync();
            return true;
        }
    }
}