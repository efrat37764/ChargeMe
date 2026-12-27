using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Data;
using DAL.Repositories;
using DTO;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace ChargeMe.Tests.Services;

public class ConnectorTypeServiceTests
{
    private readonly Mock<IConnectorTypeRepository> _repository = new();
    private readonly ConnectorTypeService _service;

    public ConnectorTypeServiceTests()
    {
        var configuration = new MapperConfiguration(expression => expression.AddProfile<MappingProfile>(), NullLoggerFactory.Instance);
        _service = new ConnectorTypeService(_repository.Object, configuration.CreateMapper());
    }

    [Fact]
    public async Task GetAllAsync_MapsConnectorTypes_WhenRepositoryReturnsConnectorTypes()
    {
        _repository.Setup(repository => repository.GetAllAsync()).ReturnsAsync(
            [new ConnectorType { Id = 1, Name = "Type", PowerKw = 22, PricePerHour = 4.5m }]);

        var result = await _service.GetAllAsync();

        var connectorType = Assert.Single(result);
        Assert.Equal(1, connectorType.Id);
        Assert.Equal("Type", connectorType.Name);
        Assert.Equal(22, connectorType.PowerKw);
        Assert.Equal(4.5m, connectorType.PricePerHour);
    }

    [Fact]
    public async Task GetByIdAsync_MapsConnectorType_WhenConnectorTypeExists()
    {
        _repository.Setup(repository => repository.GetByIdAsync(4)).ReturnsAsync(
            new ConnectorType { Id = 4, Name = "Type", PowerKw = 50, PricePerHour = 8m });

        var result = await _service.GetByIdAsync(4);

        Assert.NotNull(result);
        Assert.Equal(4, result.Id);
        Assert.Equal("Type", result.Name);
        Assert.Equal(50, result.PowerKw);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenConnectorTypeDoesNotExist()
    {
        _repository.Setup(repository => repository.GetByIdAsync(404)).ReturnsAsync((ConnectorType?)null);

        var result = await _service.GetByIdAsync(404);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_MapsAndAddsConnectorType_WhenDtoIsProvided()
    {
        ConnectorType? addedConnectorType = null;
        _repository.Setup(repository => repository.AddAsync(It.IsAny<ConnectorType>()))
            .Callback<ConnectorType>(connectorType => addedConnectorType = connectorType)
            .Returns(Task.CompletedTask);

        await _service.AddAsync(new ConnectorTypeDto { Id = 90, Name = "Type", PowerKw = 11, PricePerHour = 2m });

        Assert.NotNull(addedConnectorType);
        Assert.Equal(0, addedConnectorType.Id);
        Assert.Equal("Type", addedConnectorType.Name);
        Assert.Equal(11, addedConnectorType.PowerKw);
        Assert.Equal(2m, addedConnectorType.PricePerHour);
        _repository.Verify(repository => repository.AddAsync(It.IsAny<ConnectorType>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_MapsConnectorType_WhenConnectorTypeExists()
    {
        var connectorType = new ConnectorType { Id = 4, Name = "Before", PowerKw = 7, PricePerHour = 1m };
        _repository.Setup(repository => repository.GetByIdAsync(4)).ReturnsAsync(connectorType);
        _repository.Setup(repository => repository.UpdateAsync(connectorType)).Returns(Task.CompletedTask);

        await _service.UpdateAsync(4, new ConnectorTypeDto { Id = 90, Name = "After", PowerKw = 22, PricePerHour = 3m });

        Assert.Equal(4, connectorType.Id);
        Assert.Equal("After", connectorType.Name);
        Assert.Equal(22, connectorType.PowerKw);
        Assert.Equal(3m, connectorType.PricePerHour);
        _repository.Verify(repository => repository.UpdateAsync(connectorType), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_DoesNotUpdate_WhenConnectorTypeDoesNotExist()
    {
        _repository.Setup(repository => repository.GetByIdAsync(404)).ReturnsAsync((ConnectorType?)null);

        await _service.UpdateAsync(404, new ConnectorTypeDto { Name = "After", PowerKw = 22, PricePerHour = 3m });

        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<ConnectorType>()), Times.Never);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DeleteAsync_ReturnsRepositoryResult_WhenCalled(bool expected)
    {
        _repository.Setup(repository => repository.DeleteAsync(5)).ReturnsAsync(expected);

        var result = await _service.DeleteAsync(5);

        Assert.Equal(expected, result);
    }
}
