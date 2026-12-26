using AutoMapper;
using BLL.Mapping;
using DAL.Data;
using DTO;
using Microsoft.Extensions.Logging.Abstractions;

namespace ChargeMe.Tests.Mapping;

public class MappingProfileTests
{
    private readonly IMapper _mapper;

    public MappingProfileTests()
    {
        var configuration = new MapperConfiguration(expression => expression.AddProfile<MappingProfile>(), NullLoggerFactory.Instance);
        _mapper = configuration.CreateMapper();
    }

    [Fact]
    public void Configuration_IsValid()
    {
        var configuration = new MapperConfiguration(expression => expression.AddProfile<MappingProfile>(), NullLoggerFactory.Instance);

        configuration.AssertConfigurationIsValid();
    }

    [Fact]
    public void User_MapsToUserDto()
    {
        var source = new User { Id = 1, Name = "User", Email = "user@example.com", Phone = "123" };

        var result = _mapper.Map<UserDto>(source);

        Assert.Equal(source.Id, result.Id);
        Assert.Equal(source.Name, result.Name);
        Assert.Equal(source.Email, result.Email);
        Assert.Equal(source.Phone, result.Phone);
    }

    [Fact]
    public void UserPostDto_MapsToUser()
    {
        var source = new UserPostDto { Name = "User", Email = "user@example.com", Password = "password", Phone = "123" };

        var result = _mapper.Map<User>(source);

        Assert.Equal(source.Name, result.Name);
        Assert.Equal(source.Email, result.Email);
        Assert.Equal(source.Password, result.PasswordHash);
        Assert.Equal(source.Phone, result.Phone);
    }

    [Fact]
    public void ConnectorTypeDto_MapsToConnectorType()
    {
        var source = new ConnectorTypeDto { Id = 2, Name = "Type", PowerKw = 22, PricePerHour = 4.5m };

        var result = _mapper.Map<ConnectorType>(source);

        Assert.Equal(0, result.Id);
        Assert.Equal(source.Name, result.Name);
        Assert.Equal(source.PowerKw, result.PowerKw);
        Assert.Equal(source.PricePerHour, result.PricePerHour);
    }

    [Fact]
    public void ChargingStation_MapsToChargingStationDto()
    {
        var source = new ChargingStation
        {
            Id = 1,
            UserId = 2,
            ConnectorTypeId = 3,
            Barcode = "ABC",
            Address = new Address { City = "City", Street = "Street", HouseNumber = "1" },
            ConnectorType = new ConnectorType { Name = "Type", PowerKw = 22, PricePerHour = 4.5m }
        };

        var result = _mapper.Map<ChargingStationDto>(source);

        Assert.Equal(source.Id, result.Id);
        Assert.Equal(source.UserId, result.UserId);
        Assert.Equal(source.ConnectorTypeId.ToString(), result.ConnectorTypeId);
        Assert.Equal(source.Barcode, result.Barcode);
        Assert.Equal(source.Address.City, result.City);
        Assert.Equal(source.Address.Street, result.Street);
        Assert.Equal(source.Address.HouseNumber, result.HouseNumber);
        Assert.Equal(source.ConnectorType.PowerKw, result.PowerKw);
        Assert.Equal(source.ConnectorType.PricePerHour, result.PricePerHour);
    }

    [Fact]
    public void ChargingStationPostDto_MapsToChargingStation()
    {
        var source = new ChargingStationPostDto
        {
            UserId = 2,
            ConnectorTypeId = "3",
            Barcode = "ABC",
            City = "City",
            Street = "Street",
            HouseNumber = "1"
        };

        var result = _mapper.Map<ChargingStation>(source);

        Assert.Equal(source.UserId, result.UserId);
        Assert.Equal(3, result.ConnectorTypeId);
        Assert.Equal(source.Barcode, result.Barcode);
        Assert.Equal(source.City, result.Address.City);
        Assert.Equal(source.Street, result.Address.Street);
        Assert.Equal(source.HouseNumber, result.Address.HouseNumber);
    }

    [Fact]
    public void ChargingStationUpdateDto_MapsToChargingStation()
    {
        var source = new ChargingStationUpdateDto
        {
            ConnectorTypeId = "3",
            City = "City",
            Street = "Street",
            HouseNumber = "1"
        };

        var result = _mapper.Map<ChargingStation>(source);

        Assert.Equal(3, result.ConnectorTypeId);
        Assert.Equal(source.City, result.Address.City);
        Assert.Equal(source.Street, result.Address.Street);
        Assert.Equal(source.HouseNumber, result.Address.HouseNumber);
    }

    [Fact]
    public void Booking_MapsToBookingDto()
    {
        var source = new Booking
        {
            Id = 1,
            UserId = 2,
            ChargingStationId = 3,
            ScheduledStartTime = DateTime.UtcNow,
            ScheduledEndTime = DateTime.UtcNow.AddHours(1),
            ActualStartTime = new TimeOnly(8, 0),
            ActualEndTime = new TimeOnly(9, 0)
        };

        var result = _mapper.Map<BookingDto>(source);

        Assert.Equal(source.Id, result.Id);
        Assert.Equal(source.UserId, result.UserId);
        Assert.Equal(source.ChargingStationId, result.ChargingStationId);
        Assert.Equal(source.ScheduledStartTime, result.ScheduledStartTime);
        Assert.Equal(source.ScheduledEndTime, result.ScheduledEndTime);
        Assert.Equal(source.ActualStartTime, result.ActualStartTime);
        Assert.Equal(source.ActualEndTime, result.ActualEndTime);
    }

    [Fact]
    public void BookingPostDto_MapsToBooking()
    {
        var source = new BookingPostDto
        {
            UserId = 2,
            ChargingStationId = 3,
            ScheduledStartTime = DateTime.UtcNow,
            ScheduledEndTime = DateTime.UtcNow.AddHours(1)
        };

        var result = _mapper.Map<Booking>(source);

        Assert.Equal(source.UserId, result.UserId);
        Assert.Equal(source.ChargingStationId, result.ChargingStationId);
        Assert.Equal(source.ScheduledStartTime, result.ScheduledStartTime);
        Assert.Equal(source.ScheduledEndTime, result.ScheduledEndTime);
    }

    [Fact]
    public void DeviationReport_MapsToDeviationReportDto()
    {
        var source = new DeviationReport
        {
            Id = 1,
            BookingId = 2,
            ReportedByUserId = 3,
            CreatedAt = DateTime.UtcNow,
            DeviationDuration = 10
        };

        var result = _mapper.Map<DeviationReportDto>(source);

        Assert.Equal(source.Id, result.Id);
        Assert.Equal(source.BookingId, result.BookingId);
        Assert.Equal(source.ReportedByUserId, result.ReportedByUserId);
        Assert.Equal(source.CreatedAt, result.CreatedAt);
        Assert.Equal(source.DeviationDuration, result.DeviationDuration);
    }

    [Fact]
    public void DeviationReportPostDto_MapsToDeviationReport()
    {
        var source = new DeviationReportPostDto { BookingId = 2, ReportedByUserId = 3 };

        var result = _mapper.Map<DeviationReport>(source);

        Assert.Equal(source.BookingId, result.BookingId);
        Assert.Equal(source.ReportedByUserId, result.ReportedByUserId);
    }

    [Fact]
    public void DeviationReportUpdateDto_MapsToDeviationReport()
    {
        var source = new DeviationReportUpdateDto { DeviationDuration = 10 };

        var result = _mapper.Map<DeviationReport>(source);

        Assert.Equal(source.DeviationDuration, result.DeviationDuration);
    }
}
