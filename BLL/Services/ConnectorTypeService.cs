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
    public class ConnectorTypeService : IConnectorTypeService
    {
        private readonly IConnectorTypeRepository _connectorTypeRepository;
        private readonly IMapper _mapper;

        public ConnectorTypeService(IConnectorTypeRepository connectorTypeRepository, IMapper mapper)
        {
            _connectorTypeRepository = connectorTypeRepository;
            _mapper = mapper;
        }

        public async Task<List<ConnectorTypeDto>> GetAllAsync()
        {
            var connectorTypes = await _connectorTypeRepository.GetAllAsync();
            return _mapper.Map<List<ConnectorTypeDto>>(connectorTypes);
        }

        public async Task<ConnectorTypeDto?> GetByIdAsync(int id)
        {
            var connectorType = await _connectorTypeRepository.GetByIdAsync(id);

            if (connectorType == null)
                return null;

            return _mapper.Map<ConnectorTypeDto>(connectorType);
        }

        public async Task AddAsync(ConnectorTypeDto connectorTypeDto)
        {
            var connectorType = _mapper.Map<ConnectorType>(connectorTypeDto);
            
            await _connectorTypeRepository.AddAsync(connectorType);
        }

        public async Task UpdateAsync(ConnectorTypeDto connectorTypeDto)
        {
            var connectorType = await _connectorTypeRepository.GetByIdAsync(connectorTypeDto.Id);

            if (connectorType == null)
                return;

            _mapper.Map(connectorTypeDto, connectorType);

            await _connectorTypeRepository.UpdateAsync(connectorType);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _connectorTypeRepository.DeleteAsync(id);
        }
    }
}
