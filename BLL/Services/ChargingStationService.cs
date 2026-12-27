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
        private readonly IImageService _imageService;

        public ChargingStationService(IChargingStationRepository chargingStationRepository, IMapper mapper, IImageService imageService)
        {
            _chargingStationRepository = chargingStationRepository;
            _mapper = mapper;
            _imageService = imageService;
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
            string? imageFileName = null;

            if (dto.ImageFile != null)
            {
                imageFileName = await _imageService.SaveAsync(dto.ImageFile);
                chargingStation.Image = imageFileName;
            }

            try
            {
                await _chargingStationRepository.AddAsync(chargingStation);
            }
            catch
            {
                if (imageFileName != null)
                    _imageService.Delete(imageFileName);

                throw;
            }
        }

        public async Task UpdateAsync(int id, ChargingStationUpdateDto dto)
        {
            var station = await _chargingStationRepository.GetByIdAsync(id);

            if (station == null)
                return;

            var oldImageFileName = station.Image;
            _mapper.Map(dto, station);

            string? newImageFileName = null;
            if (dto.ImageFile != null)
            {
                newImageFileName = await _imageService.SaveAsync(dto.ImageFile);
                station.Image = newImageFileName;
            }

            try
            {
                await _chargingStationRepository.UpdateAsync(station);
            }
            catch
            {
                if (newImageFileName != null)
                    _imageService.Delete(newImageFileName);

                throw;
            }

            if (newImageFileName != null && oldImageFileName != null)
                _imageService.Delete(oldImageFileName);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var station = await _chargingStationRepository.GetByIdAsync(id);
            if (station == null)
                return false;

            var deleted = await _chargingStationRepository.DeleteAsync(id);
            if (deleted && station.Image != null)
                _imageService.Delete(station.Image);

            return deleted;
        }
    }
}
