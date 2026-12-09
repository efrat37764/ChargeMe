using DAL.Data;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public interface IConnectorTypeService
    {
        Task<List<ConnectorTypeDto>> GetAllAsync();
        Task<ConnectorTypeDto?> GetByIdAsync(int id);
        Task AddAsync(ConnectorTypeDto connectorTypeDto);
        Task UpdateAsync(int id, ConnectorTypeDto connectorTypeDto);
        Task<bool> DeleteAsync(int id);
    }
}