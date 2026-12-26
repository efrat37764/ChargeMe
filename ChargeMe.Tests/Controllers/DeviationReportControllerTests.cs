using BLL.Services;
using ChargeMe.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ChargeMe.Tests.Controllers;

public class DeviationReportControllerTests
{
    private readonly Mock<IDeviationReportService> _deviationReportService;
    private readonly DeviationReportController _controller;

    public DeviationReportControllerTests()
    {
        _deviationReportService = new Mock<IDeviationReportService>();
        _controller = new DeviationReportController(_deviationReportService.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithDeviationReports_WhenReportsExist()
    {
        var reports = new List<DeviationReportDto> { new() { Id = 1, BookingId = 2 } };
        _deviationReportService.Setup(service => service.GetAllAsync()).ReturnsAsync(reports);

        var result = await _controller.GetAll();

        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(reports, response.Value);
    }

    [Fact]
    public async Task GetById_ReturnsOkWithDeviationReport_WhenReportExists()
    {
        var report = new DeviationReportDto { Id = 1, BookingId = 2 };
        _deviationReportService.Setup(service => service.GetByIdAsync(1)).ReturnsAsync(report);

        var result = await _controller.GetById(1);

        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(report, response.Value);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenReportDoesNotExist()
    {
        _deviationReportService.Setup(service => service.GetByIdAsync(1)).ReturnsAsync((DeviationReportDto?)null);

        var result = await _controller.GetById(1);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Add_ReturnsOk_WhenServiceAddsDeviationReport()
    {
        var dto = new DeviationReportPostDto { BookingId = 2, ReportedByUserId = 3 };

        var result = await _controller.Add(dto);

        Assert.IsType<OkResult>(result);
        _deviationReportService.Verify(service => service.AddAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Update_ReturnsNoContent_WhenServiceUpdatesDeviationReport()
    {
        var dto = new DeviationReportUpdateDto { DeviationDuration = 10 };

        var result = await _controller.Update(1, dto);

        Assert.IsType<NoContentResult>(result);
        _deviationReportService.Verify(service => service.UpdateAsync(1, dto), Times.Once);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenDeviationReportIsDeleted()
    {
        _deviationReportService.Setup(service => service.DeleteAsync(1)).ReturnsAsync(true);

        var result = await _controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenDeviationReportIsNotDeleted()
    {
        _deviationReportService.Setup(service => service.DeleteAsync(1)).ReturnsAsync(false);

        var result = await _controller.Delete(1);

        Assert.IsType<NotFoundResult>(result);
    }
}
