using DAL.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class DeviationReportRepository : IDeviationReportRepository
    {
        private readonly ChargeMeDB chargeMeDB;

        public DeviationReportRepository(ChargeMeDB chargeMeDB)
        {
            this.chargeMeDB = chargeMeDB;
        }

        public async Task<List<DeviationReport>> GetAllAsync()
        {
            return await chargeMeDB.DeviationReports
                .Include(d => d.Booking)
                .Include(d => d.ReportedByUser)
                .ToListAsync();
        }

        public async Task<DeviationReport?> GetByIdAsync(int id)
        {
            return await chargeMeDB.DeviationReports
                .Include(d => d.Booking)
                .Include(d => d.ReportedByUser)
                .FirstOrDefaultAsync(d => d.Id == id);
        }
    
        public async Task AddAsync(DeviationReport deviationReport)
        {
            chargeMeDB.DeviationReports.Add(deviationReport);
            await chargeMeDB.SaveChangesAsync();
        }

        public async Task UpdateAsync(DeviationReport deviationReport)
        {
            await chargeMeDB.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var deviationReport = await chargeMeDB.DeviationReports.FindAsync(id);
            if (deviationReport == null)
                return false;

            chargeMeDB.DeviationReports.Remove(deviationReport);
            await chargeMeDB.SaveChangesAsync();
            return true;
        }
    }
}
