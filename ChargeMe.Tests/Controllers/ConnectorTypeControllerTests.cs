using BLL.Services;
using ChargeMe.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ChargeMe.Tests.Controllers;

public class ConnectorTypeControllerTests
{
    private readonly Mock<IConnectorTypeService> _connectorTypeService;
    private readonly ConnectorTypeController _controller;

    public ConnectorTypeControllerTests()
    {
        _connectorTypeService = new Mock<IConnectorTypeService>();
        _controller = new ConnectorTypeController(_connectorTypeService.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithConnectorTypes_WhenConnectorTypesExist()
    {
        var connectorTypes = new List<ConnectorTypeDto> { new() { Id = 1, Name = "Type" } };
        _connectorTypeService.Setup(service => service.GetAllAsync()).ReturnsAsync(connectorTypes);

        var result = await _controller.GetAll();

        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(connectorTypes, response.Value);
    }

    [Fact]
    public async Task GetById_ReturnsOkWithConnectorType_WhenConnectorTypeExists()
    {
        var connectorType = new ConnectorTypeDto { Id = 1, Name = "Type" };
        _connectorTypeService.Setup(service => service.GetByIdAsync(1)).ReturnsAsync(connectorType);

        var result = await _controller.GetById(1);

        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(connectorType, response.Value);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenConnectorTypeDoesNotExist()
    {
        _connectorTypeService.Setup(service => service.GetByIdAsync(1)).ReturnsAsync((ConnectorTypeDto?)null);

        var result = await _controller.GetById(1);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Add_ReturnsOk_WhenServiceAddsConnectorType()
    {
        var dto = new ConnectorTypeDto { Name = "Type" };

        var result = await _controller.Add(dto);

        Assert.IsType<OkResult>(result);
        _connectorTypeService.Verify(service => service.AddAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Update_ReturnsBadRequest_WhenIdDoesNotMatchDto()
    {
        var dto = new ConnectorTypeDto { Id = 2, Name = "Type" };

        var result = await _controller.Update(1, dto);

        Assert.IsType<BadRequestResult>(result);
        _connectorTypeService.Verify(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<ConnectorTypeDto>()), Times.Never);
    }

    [Fact]
    public async Task Update_ReturnsNoContent_WhenIdMatchesDto()
    {
        var dto = new ConnectorTypeDto { Id = 1, Name = "Type" };

        var result = await _controller.Update(1, dto);

        Assert.IsType<NoContentResult>(result);
        _connectorTypeService.Verify(service => service.UpdateAsync(1, dto), Times.Once);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenConnectorTypeIsDeleted()
    {
        _connectorTypeService.Setup(service => service.DeleteAsync(1)).ReturnsAsync(true);

        var result = await _controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenConnectorTypeIsNotDeleted()
    {
        _connectorTypeService.Setup(service => service.DeleteAsync(1)).ReturnsAsync(false);

        var result = await _controller.Delete(1);

        Assert.IsType<NotFoundResult>(result);
    }
}
