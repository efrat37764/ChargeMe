using BLL.Services;
using ChargeMe.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ChargeMe.Tests.Controllers;

public class UserControllerTests
{
    private readonly Mock<IUserService> _userService;
    private readonly UserController _controller;

    public UserControllerTests()
    {
        _userService = new Mock<IUserService>();
        _controller = new UserController(_userService.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithUsers_WhenUsersExist()
    {
        var users = new List<UserDto> { new() { Id = 1, Name = "User" } };
        _userService.Setup(service => service.GetAllAsync()).ReturnsAsync(users);

        var result = await _controller.GetAll();

        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(users, response.Value);
    }

    [Fact]
    public async Task GetById_ReturnsOkWithUser_WhenUserExists()
    {
        var user = new UserDto { Id = 1, Name = "User" };
        _userService.Setup(service => service.GetByIdAsync(1)).ReturnsAsync(user);

        var result = await _controller.GetById(1);

        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(user, response.Value);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenUserDoesNotExist()
    {
        _userService.Setup(service => service.GetByIdAsync(1)).ReturnsAsync((UserDto?)null);

        var result = await _controller.GetById(1);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Add_ReturnsOk_WhenServiceAddsUser()
    {
        var dto = new UserPostDto { Name = "User", Email = "user@example.com" };

        var result = await _controller.Add(dto);

        Assert.IsType<OkResult>(result);
        _userService.Verify(service => service.AddAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Add_ReturnsBadRequest_WhenServiceThrowsArgumentException()
    {
        var dto = new UserPostDto { Name = "User", Email = "user@example.com" };
        _userService.Setup(service => service.AddAsync(dto))
            .ThrowsAsync(new ArgumentException("Invalid image file."));

        var result = await _controller.Add(dto);

        var response = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Invalid image file.", response.Value);
    }

    [Fact]
    public async Task Update_ReturnsNoContent_WhenServiceUpdatesUser()
    {
        var dto = new UserUpdateDto { Name = "Updated User" };

        var result = await _controller.Update(1, dto);

        Assert.IsType<NoContentResult>(result);
        _userService.Verify(service => service.UpdateAsync(1, dto), Times.Once);
    }

    [Fact]
    public async Task Update_ReturnsBadRequest_WhenServiceThrowsArgumentException()
    {
        var dto = new UserUpdateDto { Name = "Updated User" };
        _userService.Setup(service => service.UpdateAsync(1, dto))
            .ThrowsAsync(new ArgumentException("Invalid image file."));

        var result = await _controller.Update(1, dto);

        var response = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Invalid image file.", response.Value);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenUserIsDeleted()
    {
        _userService.Setup(service => service.DeleteAsync(1)).ReturnsAsync(true);

        var result = await _controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenUserIsNotDeleted()
    {
        _userService.Setup(service => service.DeleteAsync(1)).ReturnsAsync(false);

        var result = await _controller.Delete(1);

        Assert.IsType<NotFoundResult>(result);
    }
}
