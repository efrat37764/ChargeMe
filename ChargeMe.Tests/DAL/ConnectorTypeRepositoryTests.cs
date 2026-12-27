using DAL.Data;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ChargeMe.Tests.DAL;

public class ConnectorTypeRepositoryTests : IDisposable
{
    private readonly SqliteConnection connection;
    private readonly ChargeMeDB db;
    private readonly ConnectorTypeRepository repository;

    public ConnectorTypeRepositoryTests()
    {
        connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        db = new ChargeMeDB(new DbContextOptionsBuilder<ChargeMeDB>().UseSqlite(connection).Options);
        db.Database.EnsureCreated();
        repository = new ConnectorTypeRepository(db);
    }

    [Fact]
    public async Task GetAll_ReturnsConnectorTypesWithStations_WhenConnectorTypesExistAsync()
    {
        var connectorType = await CreateConnectorTypeAsync("Type A");
        var station = new ChargingStation
        {
            User = CreateUser(),
            ConnectorType = connectorType,
            Address = new Address { City = "City", Street = "Main", HouseNumber = "1" },
            Barcode = "station-1",
            Bookings = new()
        };
        connectorType.ChargingStations.Add(station);
        db.ChargingStations.Add(station);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var result = await repository.GetAllAsync();

        var loadedType = Assert.Single(result);
        Assert.Single(loadedType.ChargingStations);
    }

    [Fact]
    public async Task GetById_ReturnsMatchingConnectorType_WhenIdExistsAsync()
    {
        var matchingType = await CreateConnectorTypeAsync("Matching");
        await CreateConnectorTypeAsync("Other");

        var result = await repository.GetByIdAsync(matchingType.Id);

        Assert.NotNull(result);
        Assert.Equal(matchingType.Id, result.Id);
    }

    [Fact]
    public async Task GetById_ReturnsNull_WhenIdDoesNotExistAsync()
    {
        await CreateConnectorTypeAsync("Existing");

        var result = await repository.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public async Task GetById_ReturnsNull_WhenIdIsAtIntegerBoundaryAsync(int id)
    {
        await CreateConnectorTypeAsync("Existing");

        var result = await repository.GetByIdAsync(id);

        Assert.Null(result);
    }

    [Fact]
    public async Task Add_PersistsConnectorType_WhenConnectorTypeIsValidAsync()
    {
        var connectorType = CreateConnectorType("New");

        await repository.AddAsync(connectorType);

        Assert.True(connectorType.Id > 0);
        Assert.Equal("New", await db.ConnectorTypes.AsNoTracking().Where(c => c.Id == connectorType.Id).Select(c => c.Name).SingleAsync());
    }

    [Fact]
    public async Task Update_PersistsChanges_WhenConnectorTypeIsTrackedAsync()
    {
        var connectorType = await CreateConnectorTypeAsync("Before");
        connectorType.Name = "After";

        await repository.UpdateAsync(connectorType);
        db.ChangeTracker.Clear();

        Assert.Equal("After", (await db.ConnectorTypes.AsNoTracking().SingleAsync(c => c.Id == connectorType.Id)).Name);
    }

    [Fact]
    public async Task Delete_ReturnsTrueAndRemovesConnectorType_WhenNoStationsUseItAsync()
    {
        var connectorType = await CreateConnectorTypeAsync("Unused");

        var result = await repository.DeleteAsync(connectorType.Id);

        Assert.True(result);
        Assert.False(await db.ConnectorTypes.AnyAsync(c => c.Id == connectorType.Id));
    }

    [Fact]
    public async Task Delete_ReturnsFalse_WhenConnectorTypeHasStationsAsync()
    {
        var connectorType = await CreateConnectorTypeAsync("In use");
        db.ChargingStations.Add(new ChargingStation
        {
            User = CreateUser(),
            ConnectorType = connectorType,
            Address = new Address { City = "City", Street = "Main", HouseNumber = "1" },
            Barcode = "station-1",
            Bookings = new()
        });
        await db.SaveChangesAsync();

        var result = await repository.DeleteAsync(connectorType.Id);

        Assert.False(result);
        Assert.True(await db.ConnectorTypes.AnyAsync(c => c.Id == connectorType.Id));
    }

    [Fact]
    public async Task Delete_ReturnsFalse_WhenConnectorTypeDoesNotExistAsync()
    {
        var result = await repository.DeleteAsync(999);

        Assert.False(result);
    }

    public void Dispose()
    {
        db.Dispose();
        connection.Dispose();
    }

    private async Task<ConnectorType> CreateConnectorTypeAsync(string name)
    {
        var connectorType = CreateConnectorType(name);
        db.ConnectorTypes.Add(connectorType);
        await db.SaveChangesAsync();
        return connectorType;
    }

    private static ConnectorType CreateConnectorType(string name) => new()
    {
        Name = name,
        PowerKw = 11,
        PricePerHour = 2.5m,
        ChargingStations = new()
    };

    private static User CreateUser() => new()
    {
        Name = "Station Owner",
        Email = "owner@example.com",
        PasswordHash = "hash",
        Phone = "555-0100",
        ChargingStations = new(),
        Bookings = new()
    };
}
