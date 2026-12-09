using AutoMapper;
using DAL.Data;
using DAL.Repositories;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class ChargingStationService : IChargingStationService
    {
        private readonly IChargingStationRepository _chargingStationRepository;
        private readonly IMapper _mapper;

        public ChargingStationService(IChargingStationRepository chargingStationRepository, IMapper mapper)
        {
            _chargingStationRepository = chargingStationRepository;
            _mapper = mapper;
        }

        public async Task<List<ChargingStationDto>> GetAllAsync()
        {
            var chargingStations = await _chargingStationRepository.GetAllAsync();
            return _mapper.Map<List<ChargingStationDto>>(chargingStations);
        }

        public async Task<ChargingStationDto?> GetByIdAsync(int id)
        {
            var chargingStation = await _chargingStationRepository.GetByIdAsync(id);

            if (chargingStation == null)
                return null;

            return _mapper.Map<ChargingStationDto>(chargingStation);
        }

        public async Task AddAsync(ChargingStationPostDto dto)
        {
            var chargingStation = _mapper.Map<ChargingStation>(dto);

            await _chargingStationRepository.AddAsync(chargingStation);
        }

        public async Task UpdateAsync(int id, ChargingStationUpdateDto dto)
        {
            var station = await _chargingStationRepository.GetByIdAsync(id);

            if (station == null)
                return;

            _mapper.Map(dto, station);

            await _chargingStationRepository.UpdateAsync(station);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _chargingStationRepository.DeleteAsync(id);
        }
    }
}
