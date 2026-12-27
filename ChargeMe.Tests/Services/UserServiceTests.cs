using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Data;
using DAL.Repositories;
using DTO;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace ChargeMe.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repository = new();
    private readonly UserService _service;

    public UserServiceTests()
    {
        var configuration = new MapperConfiguration(expression => expression.AddProfile<MappingProfile>(), NullLoggerFactory.Instance);
        _service = new UserService(_repository.Object, configuration.CreateMapper());
    }

    [Fact]
    public async Task GetAllAsync_MapsUsers_WhenRepositoryReturnsUsers()
    {
        _repository.Setup(repository => repository.GetAllAsync()).ReturnsAsync(
            [new User { Id = 1, Name = "User", Email = "user@example.com", Phone = "123" }]);

        var result = await _service.GetAllAsync();

        var user = Assert.Single(result);
        Assert.Equal(1, user.Id);
        Assert.Equal("User", user.Name);
        Assert.Equal("user@example.com", user.Email);
        Assert.Equal("123", user.Phone);
    }

    [Fact]
    public async Task GetByIdAsync_MapsUser_WhenUserExists()
    {
        _repository.Setup(repository => repository.GetByIdAsync(7)).ReturnsAsync(
            new User { Id = 7, Name = "User", Email = "user@example.com", Phone = "123" });

        var result = await _service.GetByIdAsync(7);

        Assert.NotNull(result);
        Assert.Equal(7, result.Id);
        Assert.Equal("user@example.com", result.Email);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenUserDoesNotExist()
    {
        _repository.Setup(repository => repository.GetByIdAsync(404)).ReturnsAsync((User?)null);

        var result = await _service.GetByIdAsync(404);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_MapsAndAddsUser_WhenUserPostDtoIsProvided()
    {
        User? addedUser = null;
        _repository.Setup(repository => repository.AddAsync(It.IsAny<User>()))
            .Callback<User>(user => addedUser = user)
            .Returns(Task.CompletedTask);
        var dto = new UserPostDto { Name = "New User", Email = "new@example.com", Password = "secret", Phone = "456" };

        await _service.AddAsync(dto);

        Assert.NotNull(addedUser);
        Assert.Equal("New User", addedUser.Name);
        Assert.Equal("new@example.com", addedUser.Email);
        Assert.Equal("secret", addedUser.PasswordHash);
        Assert.Equal("456", addedUser.Phone);
        _repository.Verify(repository => repository.AddAsync(It.IsAny<User>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_MapsAllowedFields_WhenUserExists()
    {
        var user = new User { Id = 3, Name = "Before", Email = "fixed@example.com", PasswordHash = "hash", Phone = "111" };
        _repository.Setup(repository => repository.GetByIdAsync(3)).ReturnsAsync(user);
        _repository.Setup(repository => repository.UpdateAsync(user)).Returns(Task.CompletedTask);

        await _service.UpdateAsync(3, new UserUpdateDto { Name = "After", Phone = "222" });

        Assert.Equal("After", user.Name);
        Assert.Equal("222", user.Phone);
        Assert.Equal("fixed@example.com", user.Email);
        Assert.Equal("hash", user.PasswordHash);
        _repository.Verify(repository => repository.UpdateAsync(user), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_DoesNotUpdate_WhenUserDoesNotExist()
    {
        _repository.Setup(repository => repository.GetByIdAsync(404)).ReturnsAsync((User?)null);

        await _service.UpdateAsync(404, new UserUpdateDto { Name = "After", Phone = "222" });

        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<User>()), Times.Never);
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
