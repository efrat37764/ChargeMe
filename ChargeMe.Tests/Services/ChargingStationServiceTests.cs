using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Data;
using DAL.Repositories;
using DTO;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace ChargeMe.Tests.Services;

public class ChargingStationServiceTests
{
    private readonly Mock<IChargingStationRepository> _repository = new();
    private readonly ChargingStationService _service;
    private readonly Mock<IImageService> _imageService = new();

    public ChargingStationServiceTests()
    {
        var configuration = new MapperConfiguration(expression => expression.AddProfile<MappingProfile>(), NullLoggerFactory.Instance);
        _service = new ChargingStationService(_repository.Object, configuration.CreateMapper(), _imageService.Object);
    }

    [Fact]
    public async Task GetAllAsync_MapsStations_WhenRepositoryReturnsStations()
    {
        _repository.Setup(repository => repository.GetAllAsync()).ReturnsAsync(
        [
            new ChargingStation
            {
                Id = 1, UserId = 2, ConnectorTypeId = 3, Barcode = "ABC",
                Address = new Address { City = "City", Street = "Street", HouseNumber = "1" },
                ConnectorType = new ConnectorType { Name = "Type", PowerKw = 22, PricePerHour = 4.5m }
            }
        ]);

        var result = await _service.GetAllAsync();

        var station = Assert.Single(result);
        Assert.Equal(1, station.Id);
        Assert.Equal(2, station.UserId);
        Assert.Equal("3", station.ConnectorTypeId);
        Assert.Equal("ABC", station.Barcode);
        Assert.Equal("City", station.City);
        Assert.Equal("Street", station.Street);
        Assert.Equal("1", station.HouseNumber);
        Assert.Equal(22, station.PowerKw);
        Assert.Equal(4.5m, station.PricePerHour);
    }

    [Fact]
    public async Task GetByIdAsync_MapsStation_WhenStationExists()
    {
        _repository.Setup(repository => repository.GetByIdAsync(7)).ReturnsAsync(new ChargingStation
        {
            Id = 7, UserId = 2, ConnectorTypeId = 3, Barcode = "ABC",
            Address = new Address { City = "City", Street = "Street", HouseNumber = "1" },
            ConnectorType = new ConnectorType { Name = "Type", PowerKw = 22, PricePerHour = 4.5m }
        });

        var result = await _service.GetByIdAsync(7);

        Assert.NotNull(result);
        Assert.Equal(7, result.Id);
        Assert.Equal("City", result.City);
        Assert.Equal("Type", result.ConnectorTypeName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenStationDoesNotExist()
    {
        _repository.Setup(repository => repository.GetByIdAsync(404)).ReturnsAsync((ChargingStation?)null);

        var result = await _service.GetByIdAsync(404);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_MapsAndAddsStation_WhenPostDtoIsProvided()
    {
        ChargingStation? addedStation = null;
        _repository.Setup(repository => repository.AddAsync(It.IsAny<ChargingStation>()))
            .Callback<ChargingStation>(station => addedStation = station)
            .Returns(Task.CompletedTask);
        var dto = new ChargingStationPostDto
        {
            UserId = 2, ConnectorTypeId = "3", Barcode = "ABC",
            City = "City", Street = "Street", HouseNumber = "1"
        };

        await _service.AddAsync(dto);

        Assert.NotNull(addedStation);
        Assert.Equal(2, addedStation.UserId);
        Assert.Equal(3, addedStation.ConnectorTypeId);
        Assert.Equal("ABC", addedStation.Barcode);
        Assert.Equal("City", addedStation.Address.City);
        Assert.Equal("Street", addedStation.Address.Street);
        Assert.Equal("1", addedStation.Address.HouseNumber);
        _repository.Verify(repository => repository.AddAsync(It.IsAny<ChargingStation>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_MapsAllowedFields_WhenStationExists()
    {
        var station = new ChargingStation
        {
            Id = 8, UserId = 2, ConnectorTypeId = 3, Barcode = "Keep",
            Address = new Address { City = "Old", Street = "Old Street", HouseNumber = "1" }
        };
        _repository.Setup(repository => repository.GetByIdAsync(8)).ReturnsAsync(station);
        _repository.Setup(repository => repository.UpdateAsync(station)).Returns(Task.CompletedTask);

        await _service.UpdateAsync(8, new ChargingStationUpdateDto
        {
            ConnectorTypeId = "9", City = "New", Street = "New Street", HouseNumber = "2"
        });

        Assert.Equal(9, station.ConnectorTypeId);
        Assert.Equal("New", station.Address.City);
        Assert.Equal("New Street", station.Address.Street);
        Assert.Equal("2", station.Address.HouseNumber);
        Assert.Equal(8, station.Id);
        Assert.Equal(2, station.UserId);
        Assert.Equal("Keep", station.Barcode);
        _repository.Verify(repository => repository.UpdateAsync(station), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_DoesNotUpdate_WhenStationDoesNotExist()
    {
        _repository.Setup(repository => repository.GetByIdAsync(404)).ReturnsAsync((ChargingStation?)null);

        await _service.UpdateAsync(404, new ChargingStationUpdateDto
        {
            ConnectorTypeId = "9", City = "New", Street = "New Street", HouseNumber = "2"
        });

        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<ChargingStation>()), Times.Never);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DeleteAsync_ReturnsRepositoryResult_WhenCalled(bool expected)
    {
        _repository.Setup(repository => repository.GetByIdAsync(5)).ReturnsAsync(new ChargingStation { Id = 5 });
        _repository.Setup(repository => repository.DeleteAsync(5)).ReturnsAsync(expected);

        var result = await _service.DeleteAsync(5);

        Assert.Equal(expected, result);
    }
}
