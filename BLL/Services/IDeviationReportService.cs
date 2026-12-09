using DAL.Data;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public interface IDeviationReportService
    {
        Task<List<DeviationReportDto>> GetAllAsync();
        Task<DeviationReportDto?> GetByIdAsync(int id);
        Task AddAsync(DeviationReportPostDto deviationReportPostDto);
        Task UpdateAsync(int id, DeviationReportUpdateDto deviationReportUpdateDto);
        Task<bool> DeleteAsync(int id);
    }
}