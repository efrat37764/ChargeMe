using DAL.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public interface IChargingStationRepository
    {
        Task<List<ChargingStation>> GetAllAsync();
        Task<ChargingStation?> GetByIdAsync(int id);
        Task AddAsync(ChargingStation chargingStation);
        Task UpdateAsync(ChargingStation chargingStation);
        Task<bool> DeleteAsync(int id);
    }
}