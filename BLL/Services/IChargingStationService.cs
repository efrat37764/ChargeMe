using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public interface IChargingStationService
    {
        Task<List<ChargingStationDto>> GetAllAsync();
        Task<ChargingStationDto?> GetByIdAsync(int id);
        Task AddAsync(ChargingStationPostDto dto);
        Task UpdateAsync(int id, ChargingStationUpdateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
