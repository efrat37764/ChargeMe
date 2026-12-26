using DAL.Data;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ChargeMe.Tests.DAL;

public class BookingRepositoryTests : IDisposable
{
    private readonly SqliteConnection connection;
    private readonly ChargeMeDB db;
    private readonly BookingRepository repository;

    public BookingRepositoryTests()
    {
        connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        db = new ChargeMeDB(new DbContextOptionsBuilder<ChargeMeDB>().UseSqlite(connection).Options);
        db.Database.EnsureCreated();
        repository = new BookingRepository(db);
    }

    [Fact]
    public async Task GetAll_ReturnsBookingsWithRelatedEntities_WhenBookingsExistAsync()
    {
        await CreateBookingAsync(includeDeviationReport: true);
        db.ChangeTracker.Clear();

        var result = await repository.GetAllAsync();

        var loadedBooking = Assert.Single(result);
        Assert.NotNull(loadedBooking.User);
        Assert.NotNull(loadedBooking.ChargingStation);
        Assert.NotNull(loadedBooking.DeviationReport);
    }

    [Fact]
    public async Task GetById_ReturnsMatchingBooking_WhenIdExistsAsync()
    {
        var matchingBooking = await CreateBookingAsync();
        await CreateBookingAsync();

        var result = await repository.GetByIdAsync(matchingBooking.Id);

        Assert.NotNull(result);
        Assert.Equal(matchingBooking.Id, result.Id);
        Assert.NotNull(result.User);
        Assert.NotNull(result.ChargingStation);
    }

    [Fact]
    public async Task GetById_ReturnsNull_WhenIdDoesNotExistAsync()
    {
        await CreateBookingAsync();

        var result = await repository.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public async Task GetById_ReturnsNull_WhenIdIsAtIntegerBoundaryAsync(int id)
    {
        await CreateBookingAsync();

        var result = await repository.GetByIdAsync(id);

        Assert.Null(result);
    }

    [Fact]
    public async Task Add_PersistsBooking_WhenBookingHasRequiredParentsAsync()
    {
        var user = CreateUser("owner@example.com");
        var connectorType = CreateConnectorType();
        db.Users.Add(user);
        db.ConnectorTypes.Add(connectorType);
        await db.SaveChangesAsync();
        var station = CreateStation(user, connectorType);
        db.ChargingStations.Add(station);
        await db.SaveChangesAsync();
        var booking = CreateBooking(user, station);

        await repository.AddAsync(booking);

        Assert.True(booking.Id > 0);
        Assert.Equal(user.Id, await db.Bookings.AsNoTracking().Where(b => b.Id == booking.Id).Select(b => b.UserId).SingleAsync());
    }

    [Fact]
    public async Task Update_PersistsChanges_WhenBookingIsTrackedAsync()
    {
        var booking = await CreateBookingAsync();
        booking.ScheduledEndTime = booking.ScheduledEndTime.AddHours(1);

        await repository.UpdateAsync(booking);
        db.ChangeTracker.Clear();

        Assert.Equal(new DateTime(2026, 1, 1, 12, 0, 0), (await db.Bookings.AsNoTracking().SingleAsync(b => b.Id == booking.Id)).ScheduledEndTime);
    }

    [Fact]
    public async Task Delete_ReturnsTrueAndRemovesBooking_WhenBookingExistsAsync()
    {
        var booking = await CreateBookingAsync();

        var result = await repository.DeleteAsync(booking.Id);

        Assert.True(result);
        Assert.False(await db.Bookings.AnyAsync(b => b.Id == booking.Id));
    }

    [Fact]
    public async Task Delete_ReturnsFalse_WhenBookingDoesNotExistAsync()
    {
        var result = await repository.DeleteAsync(999);

        Assert.False(result);
    }

    public void Dispose()
    {
        db.Dispose();
        connection.Dispose();
    }

    private async Task<Booking> CreateBookingAsync(bool includeDeviationReport = false)
    {
        var user = CreateUser($"owner-{Guid.NewGuid()}@example.com");
        var connectorType = CreateConnectorType();
        var reportedByUser = CreateUser($"reporter-{Guid.NewGuid()}@example.com");
        db.Users.Add(user);
        if (includeDeviationReport)
        {
            db.Users.Add(reportedByUser);
        }
        db.ConnectorTypes.Add(connectorType);
        await db.SaveChangesAsync();

        var station = CreateStation(user, connectorType);
        db.ChargingStations.Add(station);
        await db.SaveChangesAsync();
        var booking = CreateBooking(user, station);
        db.Bookings.Add(booking);
        await db.SaveChangesAsync();

        if (includeDeviationReport)
        {
            db.DeviationReports.Add(new DeviationReport
            {
                Booking = booking,
                ReportedByUser = reportedByUser,
                CreatedAt = new DateTime(2026, 1, 1, 12, 0, 0),
                DeviationDuration = 5
            });
            await db.SaveChangesAsync();
        }

        return booking;
    }

    private static User CreateUser(string email) => new()
    {
        Name = "Test User",
        Email = email,
        PasswordHash = "hash",
        Phone = "555-0100",
        ChargingStations = new(),
        Bookings = new()
    };

    private static ConnectorType CreateConnectorType() => new()
    {
        Name = "Type A",
        PowerKw = 11,
        PricePerHour = 2.5m,
        ChargingStations = new()
    };

    private static ChargingStation CreateStation(User user, ConnectorType connectorType) => new()
    {
        User = user,
        ConnectorType = connectorType,
        Address = new Address { City = "City", Street = "Main", HouseNumber = "1" },
        Barcode = $"station-{Guid.NewGuid()}",
        Bookings = new()
    };

    private static Booking CreateBooking(User user, ChargingStation station) => new()
    {
        User = user,
        ChargingStation = station,
        ScheduledStartTime = new DateTime(2026, 1, 1, 10, 0, 0),
        ScheduledEndTime = new DateTime(2026, 1, 1, 11, 0, 0)
    };
}
