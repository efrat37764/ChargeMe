using DAL.Data;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ChargeMe.Tests.DAL;

public class UserRepositoryTests : IDisposable
{
    private readonly SqliteConnection connection;
    private readonly ChargeMeDB db;
    private readonly UserRepository repository;

    public UserRepositoryTests()
    {
        connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        db = new ChargeMeDB(new DbContextOptionsBuilder<ChargeMeDB>().UseSqlite(connection).Options);
        db.Database.EnsureCreated();
        repository = new UserRepository(db);
    }

    [Fact]
    public async Task GetAll_ReturnsUsersWithRelatedEntities_WhenUsersExistAsync()
    {
        var connectorType = new ConnectorType { Name = "Type A", PowerKw = 11, PricePerHour = 2.5m, ChargingStations = new() };
        db.ConnectorTypes.Add(connectorType);
        await db.SaveChangesAsync();

        var user = CreateUser("owner@example.com");
        var station = CreateStation(user, connectorType);
        var booking = CreateBooking(user, station);
        user.ChargingStations.Add(station);
        user.Bookings.Add(booking);
        station.Bookings.Add(booking);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var result = await repository.GetAllAsync();

        var loadedUser = Assert.Single(result);
        Assert.Single(loadedUser.ChargingStations);
        Assert.Single(loadedUser.Bookings);
    }

    [Fact]
    public async Task GetById_ReturnsMatchingUser_WhenIdExistsAsync()
    {
        var user = CreateUser("match@example.com");
        db.Users.Add(user);
        await db.SaveChangesAsync();
        db.Users.Add(CreateUser("other@example.com"));
        await db.SaveChangesAsync();

        var result = await repository.GetByIdAsync(user.Id);

        Assert.NotNull(result);
        Assert.Equal(user.Id, result.Id);
    }

    [Fact]
    public async Task GetById_ReturnsNull_WhenIdDoesNotExistAsync()
    {
        db.Users.Add(CreateUser("existing@example.com"));
        await db.SaveChangesAsync();

        var result = await repository.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public async Task GetById_ReturnsNull_WhenIdIsAtIntegerBoundaryAsync(int id)
    {
        db.Users.Add(CreateUser("existing@example.com"));
        await db.SaveChangesAsync();

        var result = await repository.GetByIdAsync(id);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByEmail_ReturnsMatchingUser_WhenEmailExistsAsync()
    {
        var user = CreateUser("match@example.com");
        db.Users.AddRange(user, CreateUser("other@example.com"));
        await db.SaveChangesAsync();

        var result = await repository.GetByEmailAsync("match@example.com");

        Assert.NotNull(result);
        Assert.Equal(user.Id, result.Id);
    }

    [Fact]
    public async Task GetByEmail_ReturnsNull_WhenEmailDoesNotExistAsync()
    {
        db.Users.Add(CreateUser("existing@example.com"));
        await db.SaveChangesAsync();

        var result = await repository.GetByEmailAsync("missing@example.com");

        Assert.Null(result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task GetByEmail_ReturnsNull_WhenEmailIsNullOrEmptyAsync(string? email)
    {
        db.Users.Add(CreateUser("existing@example.com"));
        await db.SaveChangesAsync();

        var result = await repository.GetByEmailAsync(email!);

        Assert.Null(result);
    }

    [Fact]
    public async Task Add_PersistsUser_WhenUserIsValidAsync()
    {
        var user = CreateUser("new@example.com");

        await repository.AddAsync(user);

        Assert.True(user.Id > 0);
        Assert.Equal("new@example.com", await db.Users.AsNoTracking().Where(u => u.Id == user.Id).Select(u => u.Email).SingleAsync());
    }

    [Fact]
    public async Task Update_PersistsChanges_WhenUserIsTrackedAsync()
    {
        var user = CreateUser("before@example.com");
        db.Users.Add(user);
        await db.SaveChangesAsync();
        user.Name = "Updated";

        await repository.UpdateAsync(user);
        db.ChangeTracker.Clear();

        Assert.Equal("Updated", (await db.Users.AsNoTracking().SingleAsync(u => u.Id == user.Id)).Name);
    }

    [Fact]
    public async Task Delete_ReturnsTrueAndRemovesUser_WhenUserExistsAsync()
    {
        var user = CreateUser("delete@example.com");
        db.Users.Add(user);
        await db.SaveChangesAsync();

        var result = await repository.DeleteAsync(user.Id);

        Assert.True(result);
        Assert.False(await db.Users.AnyAsync(u => u.Id == user.Id));
    }

    [Fact]
    public async Task Delete_ReturnsFalse_WhenUserDoesNotExistAsync()
    {
        var result = await repository.DeleteAsync(999);

        Assert.False(result);
    }

    public void Dispose()
    {
        db.Dispose();
        connection.Dispose();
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

    private static ChargingStation CreateStation(User user, ConnectorType connectorType) => new()
    {
        User = user,
        ConnectorType = connectorType,
        Address = new Address { City = "City", Street = "Main", HouseNumber = "1" },
        Barcode = "station-1",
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
