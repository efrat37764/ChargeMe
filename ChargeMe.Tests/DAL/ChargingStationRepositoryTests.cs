using DAL.Data;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ChargeMe.Tests.DAL;

public class ChargingStationRepositoryTests : IDisposable
{
    private readonly SqliteConnection connection;
    private readonly ChargeMeDB db;
    private readonly ChargingStationRepository repository;

    public ChargingStationRepositoryTests()
    {
        connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        db = new ChargeMeDB(new DbContextOptionsBuilder<ChargeMeDB>().UseSqlite(connection).Options);
        db.Database.EnsureCreated();
        repository = new ChargingStationRepository(db);
    }

    [Fact]
    public async Task GetAll_ReturnsStationsWithRelatedEntities_WhenStationsExistAsync()
    {
        var station = await CreateStationAsync("station-1");
        var booking = new Booking
        {
            User = station.User,
            ChargingStation = station,
            ScheduledStartTime = new DateTime(2026, 1, 1, 10, 0, 0),
            ScheduledEndTime = new DateTime(2026, 1, 1, 11, 0, 0)
        };
        station.Bookings.Add(booking);
        db.Bookings.Add(booking);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var result = await repository.GetAllAsync();

        var loadedStation = Assert.Single(result);
        Assert.NotNull(loadedStation.User);
        Assert.NotNull(loadedStation.ConnectorType);
        Assert.Single(loadedStation.Bookings);
    }

    [Fact]
    public async Task GetById_ReturnsMatchingStation_WhenIdExistsAsync()
    {
        var matchingStation = await CreateStationAsync("matching");
        await CreateStationAsync("other");

        var result = await repository.GetByIdAsync(matchingStation.Id);

        Assert.NotNull(result);
        Assert.Equal(matchingStation.Id, result.Id);
        Assert.NotNull(result.User);
        Assert.NotNull(result.ConnectorType);
    }

    [Fact]
    public async Task GetById_ReturnsNull_WhenIdDoesNotExistAsync()
    {
        await CreateStationAsync("existing");

        var result = await repository.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public async Task GetById_ReturnsNull_WhenIdIsAtIntegerBoundaryAsync(int id)
    {
        await CreateStationAsync("existing");

        var result = await repository.GetByIdAsync(id);

        Assert.Null(result);
    }

    [Fact]
    public async Task Add_PersistsStation_WhenStationIsValidAsync()
    {
        var user = CreateUser();
        var connectorType = CreateConnectorType();
        db.Users.Add(user);
        db.ConnectorTypes.Add(connectorType);
        await db.SaveChangesAsync();
        var station = CreateStation(user, connectorType, "new");

        await repository.AddAsync(station);

        Assert.True(station.Id > 0);
        Assert.Equal("new", await db.ChargingStations.AsNoTracking().Where(s => s.Id == station.Id).Select(s => s.Barcode).SingleAsync());
    }

    [Fact]
    public async Task Update_PersistsChanges_WhenStationIsTrackedAsync()
    {
        var station = await CreateStationAsync("before");
        station.Barcode = "after";

        await repository.UpdateAsync(station);
        db.ChangeTracker.Clear();

        Assert.Equal("after", (await db.ChargingStations.AsNoTracking().SingleAsync(s => s.Id == station.Id)).Barcode);
    }

    [Fact]
    public async Task Delete_ReturnsTrueAndRemovesStation_WhenStationExistsAsync()
    {
        var station = await CreateStationAsync("delete");

        var result = await repository.DeleteAsync(station.Id);

        Assert.True(result);
        Assert.False(await db.ChargingStations.AnyAsync(s => s.Id == station.Id));
    }

    [Fact]
    public async Task Delete_ReturnsFalse_WhenStationDoesNotExistAsync()
    {
        var result = await repository.DeleteAsync(999);

        Assert.False(result);
    }

    public void Dispose()
    {
        db.Dispose();
        connection.Dispose();
    }

    private async Task<ChargingStation> CreateStationAsync(string barcode)
    {
        var user = CreateUser();
        var connectorType = CreateConnectorType();
        db.Users.Add(user);
        db.ConnectorTypes.Add(connectorType);
        await db.SaveChangesAsync();
        var station = CreateStation(user, connectorType, barcode);
        db.ChargingStations.Add(station);
        await db.SaveChangesAsync();
        return station;
    }

    private static User CreateUser() => new()
    {
        Name = "Station Owner",
        Email = "owner@example.com",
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

    private static ChargingStation CreateStation(User user, ConnectorType connectorType, string barcode) => new()
    {
        User = user,
        ConnectorType = connectorType,
        Address = new Address { City = "City", Street = "Main", HouseNumber = "1" },
        Barcode = barcode,
        Bookings = new()
    };
}
