using DAL.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class ConnectorTypeRepository : IConnectorTypeRepository
    {
        private readonly ChargeMeDB chargeMeDB;

        public ConnectorTypeRepository(ChargeMeDB chargeMeDB)
        {
            this.chargeMeDB = chargeMeDB;
        }
        public async Task<List<ConnectorType>> GetAllAsync()
        {
            return await chargeMeDB.ConnectorTypes
                .Include(c => c.ChargingStations)
                .ToListAsync();
        }

        public async Task<ConnectorType?> GetByIdAsync(int id)
        {
            return await chargeMeDB.ConnectorTypes
                .Include(c => c.ChargingStations)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AddAsync(ConnectorType connectorType)
        {
            chargeMeDB.ConnectorTypes.Add(connectorType);
            await chargeMeDB.SaveChangesAsync();
        }

        public async Task UpdateAsync(ConnectorType connectorType)
        {
            await chargeMeDB.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var connectorType = await chargeMeDB.ConnectorTypes
                .Include(c => c.ChargingStations)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (connectorType == null)
                return false;

            if (connectorType.ChargingStations.Any())
                return false;

            chargeMeDB.ConnectorTypes.Remove(connectorType);
            await chargeMeDB.SaveChangesAsync();
            return true;

        }
    }
}
