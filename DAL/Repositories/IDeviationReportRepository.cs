using DAL.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public interface IDeviationReportRepository
    {
        Task<List<DeviationReport>> GetAllAsync();
        Task<DeviationReport?> GetByIdAsync(int id);
        Task AddAsync(DeviationReport deviationReport);
        Task UpdateAsync(DeviationReport deviationReport);
        Task<bool> DeleteAsync(int id);
    }
}
