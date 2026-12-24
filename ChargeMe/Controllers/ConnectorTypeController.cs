using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ChargeMe.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConnectorTypeController : ControllerBase
    {
        private readonly IConnectorTypeService _connectorTypeService;

        public ConnectorTypeController(IConnectorTypeService connectorTypeService)
        {
            _connectorTypeService = connectorTypeService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ConnectorTypeDto>>> GetAll()
        {
            var connectorTypes = await _connectorTypeService.GetAllAsync();
            return Ok(connectorTypes);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ConnectorTypeDto>> GetById(int id)
        {
            var connectorType = await _connectorTypeService.GetByIdAsync(id);

            if (connectorType == null)
                return NotFound();

            return Ok(connectorType);
        }

        [HttpPost]
        public async Task<IActionResult> Add(ConnectorTypeDto dto)
        {
            await _connectorTypeService.AddAsync(dto);
            return Ok();
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, ConnectorTypeDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            await _connectorTypeService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _connectorTypeService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
