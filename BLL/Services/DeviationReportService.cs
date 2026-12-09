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
    public class DeviationReportService : IDeviationReportService
    {
        private readonly IDeviationReportRepository _deviationReportRepository;
        private readonly IMapper _mapper;

        public DeviationReportService(IDeviationReportRepository deviationReportRepository, IMapper mapper)
        {
            _deviationReportRepository = deviationReportRepository;
            _mapper = mapper;
        }

        public async Task<List<DeviationReportDto>> GetAllAsync()
        {
            var deviationReports = await _deviationReportRepository.GetAllAsync();
            return _mapper.Map<List<DeviationReportDto>>(deviationReports);
        }

        public async Task<DeviationReportDto?> GetByIdAsync(int id)
        {
            var deviationReport = await _deviationReportRepository.GetByIdAsync(id);

            if (deviationReport == null)
                return null;

            return _mapper.Map<DeviationReportDto>(deviationReport);
        }

        public async Task AddAsync(DeviationReportPostDto deviationReportPostDto)
        {
            var deviationReport = _mapper.Map<DeviationReport>(deviationReportPostDto);
            deviationReport.CreatedAt = DateTime.UtcNow;
            await _deviationReportRepository.AddAsync(deviationReport);
        }

        public async Task UpdateAsync(DeviationReportUpdateDto deviationReportUpdateDto)
        {
            var existing = await _deviationReportRepository.GetByIdAsync(deviationReportUpdateDto.Id);

            if (existing == null)
                throw new KeyNotFoundException($"DeviationReport {deviationReportUpdateDto.Id} not found");

            _mapper.Map(deviationReportUpdateDto, existing);
            await _deviationReportRepository.UpdateAsync(existing);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _deviationReportRepository.DeleteAsync(id);
        }
    }
}