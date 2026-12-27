using DAL.Data;
using DAL.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ChargeMe.Tests.DAL;

public class DeviationReportRepositoryTests : IDisposable
{
    private readonly SqliteConnection connection;
    private readonly ChargeMeDB db;
    private readonly DeviationReportRepository repository;

    public DeviationReportRepositoryTests()
    {
        connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        db = new ChargeMeDB(new DbContextOptionsBuilder<ChargeMeDB>().UseSqlite(connection).Options);
        db.Database.EnsureCreated();
        repository = new DeviationReportRepository(db);
    }

    [Fact]
    public async Task GetAll_ReturnsReportsWithRelatedEntities_WhenReportsExistAsync()
    {
        await CreateDeviationReportAsync();
        db.ChangeTracker.Clear();

        var result = await repository.GetAllAsync();

        var report = Assert.Single(result);
        Assert.NotNull(report.Booking);
        Assert.NotNull(report.ReportedByUser);
    }

    [Fact]
    public async Task GetById_ReturnsMatchingReport_WhenIdExistsAsync()
    {
        var matchingReport = await CreateDeviationReportAsync();
        await CreateDeviationReportAsync();

        var result = await repository.GetByIdAsync(matchingReport.Id);

        Assert.NotNull(result);
        Assert.Equal(matchingReport.Id, result.Id);
        Assert.NotNull(result.Booking);
        Assert.NotNull(result.ReportedByUser);
    }

    [Fact]
    public async Task GetById_ReturnsNull_WhenIdDoesNotExistAsync()
    {
        await CreateDeviationReportAsync();

        var result = await repository.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(int.MaxValue)]
    public async Task GetById_ReturnsNull_WhenIdIsAtIntegerBoundaryAsync(int id)
    {
        await CreateDeviationReportAsync();

        var result = await repository.GetByIdAsync(id);

        Assert.Null(result);
    }

    [Fact]
    public async Task Add_PersistsReport_WhenRequiredParentsExistAsync()
    {
        var booking = await CreateBookingAsync();
        var reportedByUser = CreateUser($"reporter-{Guid.NewGuid()}@example.com");
        db.Users.Add(reportedByUser);
        await db.SaveChangesAsync();
        var report = CreateReport(booking, reportedByUser);

        await repository.AddAsync(report);

        Assert.True(report.Id > 0);
        Assert.Equal(booking.Id, await db.DeviationReports.AsNoTracking().Where(r => r.Id == report.Id).Select(r => r.BookingId).SingleAsync());
    }

    [Fact]
    public async Task Update_PersistsChanges_WhenReportIsTrackedAsync()
    {
        var report = await CreateDeviationReportAsync();
        report.DeviationDuration = 30;

        await repository.UpdateAsync(report);
        db.ChangeTracker.Clear();

        Assert.Equal(30, (await db.DeviationReports.AsNoTracking().SingleAsync(r => r.Id == report.Id)).DeviationDuration);
    }

    [Fact]
    public async Task Delete_ReturnsTrueAndRemovesReport_WhenReportExistsAsync()
    {
        var report = await CreateDeviationReportAsync();

        var result = await repository.DeleteAsync(report.Id);

        Assert.True(result);
        Assert.False(await db.DeviationReports.AnyAsync(r => r.Id == report.Id));
    }

    [Fact]
    public async Task Delete_ReturnsFalse_WhenReportDoesNotExistAsync()
    {
        var result = await repository.DeleteAsync(999);

        Assert.False(result);
    }

    public void Dispose()
    {
        db.Dispose();
        connection.Dispose();
    }

    private async Task<DeviationReport> CreateDeviationReportAsync()
    {
        var booking = await CreateBookingAsync();
        var reportedByUser = CreateUser($"reporter-{Guid.NewGuid()}@example.com");
        db.Users.Add(reportedByUser);
        await db.SaveChangesAsync();
        var report = CreateReport(booking, reportedByUser);
        db.DeviationReports.Add(report);
        await db.SaveChangesAsync();
        return report;
    }

    private async Task<Booking> CreateBookingAsync()
    {
        var user = CreateUser($"owner-{Guid.NewGuid()}@example.com");
        var connectorType = CreateConnectorType();
        db.Users.Add(user);
        db.ConnectorTypes.Add(connectorType);
        await db.SaveChangesAsync();
        var station = new ChargingStation
        {
            User = user,
            ConnectorType = connectorType,
            Address = new Address { City = "City", Street = "Main", HouseNumber = "1" },
            Barcode = $"station-{Guid.NewGuid()}",
            Bookings = new()
        };
        db.ChargingStations.Add(station);
        await db.SaveChangesAsync();
        var booking = new Booking
        {
            User = user,
            ChargingStation = station,
            ScheduledStartTime = new DateTime(2026, 1, 1, 10, 0, 0),
            ScheduledEndTime = new DateTime(2026, 1, 1, 11, 0, 0)
        };
        db.Bookings.Add(booking);
        await db.SaveChangesAsync();
        return booking;
    }

    private static DeviationReport CreateReport(Booking booking, User reportedByUser) => new()
    {
        Booking = booking,
        ReportedByUser = reportedByUser,
        CreatedAt = new DateTime(2026, 1, 1, 12, 0, 0),
        DeviationDuration = 5
    };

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
        Name = $"Type {Guid.NewGuid()}",
        PowerKw = 11,
        PricePerHour = 2.5m,
        ChargingStations = new()
    };
}
