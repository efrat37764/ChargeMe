using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ChargeMe.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChargingStationController : ControllerBase
    {
        private readonly IChargingStationService _chargingStationService;

        public ChargingStationController(IChargingStationService chargingStationService)
        {
            this._chargingStationService = chargingStationService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ChargingStationDto>>> GetAll()
        {
            var stations = await _chargingStationService.GetAllAsync();
            return Ok(stations);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ChargingStationDto>> GetById(int id)
        {
            var station = await _chargingStationService.GetByIdAsync(id);

            if (station == null)
                return NotFound();

            return Ok(station);
        }

        [HttpPost]
        public async Task<IActionResult> Add(ChargingStationPostDto dto)
        {
            await _chargingStationService.AddAsync(dto);
            return Ok();
        }


        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, ChargingStationUpdateDto dto)
        {
            await _chargingStationService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _chargingStationService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();

        }
    }
}
