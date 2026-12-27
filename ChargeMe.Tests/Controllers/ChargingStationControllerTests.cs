using BLL.Services;
using ChargeMe.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ChargeMe.Tests.Controllers;

public class ChargingStationControllerTests
{
    private readonly Mock<IChargingStationService> _chargingStationService;
    private readonly ChargingStationController _controller;

    public ChargingStationControllerTests()
    {
        _chargingStationService = new Mock<IChargingStationService>();
        _controller = new ChargingStationController(_chargingStationService.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithStations_WhenStationsExist()
    {
        var stations = new List<ChargingStationDto> { new() { Id = 1, Barcode = "ABC" } };
        _chargingStationService.Setup(service => service.GetAllAsync()).ReturnsAsync(stations);

        var result = await _controller.GetAll();

        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(stations, response.Value);
    }

    [Fact]
    public async Task GetById_ReturnsOkWithStation_WhenStationExists()
    {
        var station = new ChargingStationDto { Id = 1, Barcode = "ABC" };
        _chargingStationService.Setup(service => service.GetByIdAsync(1)).ReturnsAsync(station);

        var result = await _controller.GetById(1);

        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(station, response.Value);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenStationDoesNotExist()
    {
        _chargingStationService.Setup(service => service.GetByIdAsync(1)).ReturnsAsync((ChargingStationDto?)null);

        var result = await _controller.GetById(1);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Add_ReturnsOk_WhenServiceAddsStation()
    {
        var dto = new ChargingStationPostDto { Barcode = "ABC", City = "City" };

        var result = await _controller.Add(dto);

        Assert.IsType<OkResult>(result);
        _chargingStationService.Verify(service => service.AddAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Add_ReturnsBadRequest_WhenServiceThrowsArgumentException()
    {
        var dto = new ChargingStationPostDto { Barcode = "ABC", City = "City" };
        _chargingStationService
            .Setup(service => service.AddAsync(dto))
            .ThrowsAsync(new ArgumentException("Invalid image file."));

        var result = await _controller.Add(dto);

        var response = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Invalid image file.", response.Value);
    }

    [Fact]
    public async Task Update_ReturnsNoContent_WhenServiceUpdatesStation()
    {
        var dto = new ChargingStationUpdateDto { City = "Updated City" };

        var result = await _controller.Update(1, dto);

        Assert.IsType<NoContentResult>(result);
        _chargingStationService.Verify(service => service.UpdateAsync(1, dto), Times.Once);
    }

    [Fact]
    public async Task Update_ReturnsBadRequest_WhenServiceThrowsArgumentException()
    {
        var dto = new ChargingStationUpdateDto { City = "Updated City" };
        _chargingStationService
            .Setup(service => service.UpdateAsync(1, dto))
            .ThrowsAsync(new ArgumentException("Invalid image file."));

        var result = await _controller.Update(1, dto);

        var response = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Invalid image file.", response.Value);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenStationIsDeleted()
    {
        _chargingStationService.Setup(service => service.DeleteAsync(1)).ReturnsAsync(true);

        var result = await _controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenStationIsNotDeleted()
    {
        _chargingStationService.Setup(service => service.DeleteAsync(1)).ReturnsAsync(false);

        var result = await _controller.Delete(1);

        Assert.IsType<NotFoundResult>(result);
    }
}
