using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ChargeMe.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeviationReportController : ControllerBase
    {
        private readonly IDeviationReportService _deviationReportService;

        public DeviationReportController(IDeviationReportService deviationReportService)
        {
            this._deviationReportService = deviationReportService;
        }

        [HttpGet]
        public async Task<ActionResult<List<DeviationReportDto>>> GetAll()
        {
            var deviationReports = await _deviationReportService.GetAllAsync();
            return Ok(deviationReports);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<DeviationReportDto>> GetById(int id)
        {
            var deviationReport = await _deviationReportService.GetByIdAsync(id);

            if (deviationReport == null)
                return NotFound();

            return Ok(deviationReport);
        }

        [HttpPost]
        public async Task<IActionResult> Add(DeviationReportPostDto dto)
        {
            await _deviationReportService.AddAsync(dto);
            return Ok();
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, DeviationReportUpdateDto dto)
        {
            await _deviationReportService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _deviationReportService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
