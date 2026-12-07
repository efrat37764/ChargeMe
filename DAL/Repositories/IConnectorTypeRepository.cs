using DAL.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public interface IConnectorTypeRepository
    {
        Task<List<ConnectorType>> GetAllAsync();
        Task<ConnectorType?> GetByIdAsync(int id);
        Task AddAsync(ConnectorType connectorType);
        Task UpdateAsync(ConnectorType connectorType);
        Task<bool> DeleteAsync(int id);
    }
}
