using BLL.Services;
using ChargeMe.Controllers;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ChargeMe.Tests.Controllers;

public class BookingControllerTests
{
    private readonly Mock<IBookingService> _bookingService;
    private readonly BookingController _controller;

    public BookingControllerTests()
    {
        _bookingService = new Mock<IBookingService>();
        _controller = new BookingController(_bookingService.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithBookings_WhenBookingsExist()
    {
        var bookings = new List<BookingDto> { new() { Id = 1, UserId = 2 } };
        _bookingService.Setup(service => service.GetAllAsync()).ReturnsAsync(bookings);

        var result = await _controller.GetAll();

        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(bookings, response.Value);
    }

    [Fact]
    public async Task GetById_ReturnsOkWithBooking_WhenBookingExists()
    {
        var booking = new BookingDto { Id = 1, UserId = 2 };
        _bookingService.Setup(service => service.GetByIdAsync(1)).ReturnsAsync(booking);

        var result = await _controller.GetById(1);

        var response = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(booking, response.Value);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenBookingDoesNotExist()
    {
        _bookingService.Setup(service => service.GetByIdAsync(1)).ReturnsAsync((BookingDto?)null);

        var result = await _controller.GetById(1);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Add_ReturnsOk_WhenServiceAddsBooking()
    {
        var dto = new BookingPostDto { UserId = 2, ChargingStationId = 3 };

        var result = await _controller.Add(dto);

        Assert.IsType<OkResult>(result);
        _bookingService.Verify(service => service.AddAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenBookingIsDeleted()
    {
        _bookingService.Setup(service => service.DeleteAsync(1)).ReturnsAsync(true);

        var result = await _controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenBookingIsNotDeleted()
    {
        _bookingService.Setup(service => service.DeleteAsync(1)).ReturnsAsync(false);

        var result = await _controller.Delete(1);

        Assert.IsType<NotFoundResult>(result);
    }
}
