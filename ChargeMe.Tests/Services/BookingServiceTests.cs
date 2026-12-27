using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Data;
using DAL.Repositories;
using DTO;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace ChargeMe.Tests.Services;

public class BookingServiceTests
{
    private readonly Mock<IBookingRepository> _repository = new();
    private readonly BookingService _service;

    public BookingServiceTests()
    {
        var configuration = new MapperConfiguration(expression => expression.AddProfile<MappingProfile>(), NullLoggerFactory.Instance);
        _service = new BookingService(_repository.Object, configuration.CreateMapper());
    }

    [Fact]
    public async Task GetAllAsync_MapsBookings_WhenRepositoryReturnsBookings()
    {
        var booking = new Booking
        {
            Id = 1, UserId = 2, ChargingStationId = 3,
            ScheduledStartTime = new DateTime(2026, 1, 1, 10, 0, 0),
            ScheduledEndTime = new DateTime(2026, 1, 1, 11, 0, 0),
            ActualStartTime = new TimeOnly(10, 5), ActualEndTime = new TimeOnly(10, 55)
        };
        _repository.Setup(repository => repository.GetAllAsync()).ReturnsAsync([booking]);

        var result = await _service.GetAllAsync();

        var mappedBooking = Assert.Single(result);
        Assert.Equal(booking.Id, mappedBooking.Id);
        Assert.Equal(booking.UserId, mappedBooking.UserId);
        Assert.Equal(booking.ChargingStationId, mappedBooking.ChargingStationId);
        Assert.Equal(booking.ScheduledStartTime, mappedBooking.ScheduledStartTime);
        Assert.Equal(booking.ScheduledEndTime, mappedBooking.ScheduledEndTime);
        Assert.Equal(booking.ActualStartTime, mappedBooking.ActualStartTime);
        Assert.Equal(booking.ActualEndTime, mappedBooking.ActualEndTime);
    }

    [Fact]
    public async Task GetByIdAsync_MapsBooking_WhenBookingExists()
    {
        var booking = new Booking
        {
            Id = 8, UserId = 2, ChargingStationId = 3,
            ScheduledStartTime = new DateTime(2026, 1, 1, 10, 0, 0),
            ScheduledEndTime = new DateTime(2026, 1, 1, 11, 0, 0)
        };
        _repository.Setup(repository => repository.GetByIdAsync(8)).ReturnsAsync(booking);

        var result = await _service.GetByIdAsync(8);

        Assert.NotNull(result);
        Assert.Equal(8, result.Id);
        Assert.Equal(2, result.UserId);
        Assert.Equal(3, result.ChargingStationId);
        Assert.Equal(booking.ScheduledStartTime, result.ScheduledStartTime);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenBookingDoesNotExist()
    {
        _repository.Setup(repository => repository.GetByIdAsync(404)).ReturnsAsync((Booking?)null);

        var result = await _service.GetByIdAsync(404);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_MapsAndAddsBooking_WhenPostDtoIsProvided()
    {
        Booking? addedBooking = null;
        _repository.Setup(repository => repository.AddAsync(It.IsAny<Booking>()))
            .Callback<Booking>(booking => addedBooking = booking)
            .Returns(Task.CompletedTask);
        var start = new DateTime(2026, 1, 1, 10, 0, 0);
        var dto = new BookingPostDto
        {
            UserId = 2, ChargingStationId = 3,
            ScheduledStartTime = start, ScheduledEndTime = start.AddHours(1)
        };

        await _service.AddAsync(dto);

        Assert.NotNull(addedBooking);
        Assert.Equal(2, addedBooking.UserId);
        Assert.Equal(3, addedBooking.ChargingStationId);
        Assert.Equal(start, addedBooking.ScheduledStartTime);
        Assert.Equal(start.AddHours(1), addedBooking.ScheduledEndTime);
        Assert.Null(addedBooking.ActualStartTime);
        Assert.Null(addedBooking.ActualEndTime);
        _repository.Verify(repository => repository.AddAsync(It.IsAny<Booking>()), Times.Once);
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
