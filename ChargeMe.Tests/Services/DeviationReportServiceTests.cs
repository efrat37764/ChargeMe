using AutoMapper;
using BLL.Mapping;
using BLL.Services;
using DAL.Data;
using DAL.Repositories;
using DTO;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace ChargeMe.Tests.Services;

public class DeviationReportServiceTests
{
    private readonly Mock<IDeviationReportRepository> _repository = new();
    private readonly DeviationReportService _service;

    public DeviationReportServiceTests()
    {
        var configuration = new MapperConfiguration(expression => expression.AddProfile<MappingProfile>(), NullLoggerFactory.Instance);
        _service = new DeviationReportService(_repository.Object, configuration.CreateMapper());
    }

    [Fact]
    public async Task GetAllAsync_MapsReports_WhenRepositoryReturnsReports()
    {
        var createdAt = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);
        _repository.Setup(repository => repository.GetAllAsync()).ReturnsAsync(
            [new DeviationReport { Id = 1, BookingId = 2, ReportedByUserId = 3, CreatedAt = createdAt, DeviationDuration = 15 }]);

        var result = await _service.GetAllAsync();

        var report = Assert.Single(result);
        Assert.Equal(1, report.Id);
        Assert.Equal(2, report.BookingId);
        Assert.Equal(3, report.ReportedByUserId);
        Assert.Equal(createdAt, report.CreatedAt);
        Assert.Equal(15, report.DeviationDuration);
    }

    [Fact]
    public async Task GetByIdAsync_MapsReport_WhenReportExists()
    {
        var createdAt = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);
        _repository.Setup(repository => repository.GetByIdAsync(7)).ReturnsAsync(
            new DeviationReport { Id = 7, BookingId = 2, ReportedByUserId = 3, CreatedAt = createdAt, DeviationDuration = 15 });

        var result = await _service.GetByIdAsync(7);

        Assert.NotNull(result);
        Assert.Equal(7, result.Id);
        Assert.Equal(2, result.BookingId);
        Assert.Equal(3, result.ReportedByUserId);
        Assert.Equal(createdAt, result.CreatedAt);
        Assert.Equal(15, result.DeviationDuration);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenReportDoesNotExist()
    {
        _repository.Setup(repository => repository.GetByIdAsync(404)).ReturnsAsync((DeviationReport?)null);

        var result = await _service.GetByIdAsync(404);

        Assert.Null(result);
    }

    [Fact]
    public async Task AddAsync_MapsReportAndSetsCreationTime_WhenPostDtoIsProvided()
    {
        DeviationReport? addedReport = null;
        _repository.Setup(repository => repository.AddAsync(It.IsAny<DeviationReport>()))
            .Callback<DeviationReport>(report => addedReport = report)
            .Returns(Task.CompletedTask);
        var beforeCall = DateTime.UtcNow;

        await _service.AddAsync(new DeviationReportPostDto { BookingId = 2, ReportedByUserId = 3 });

        var afterCall = DateTime.UtcNow;
        Assert.NotNull(addedReport);
        Assert.Equal(2, addedReport.BookingId);
        Assert.Equal(3, addedReport.ReportedByUserId);
        Assert.InRange(addedReport.CreatedAt, beforeCall, afterCall);
        _repository.Verify(repository => repository.AddAsync(It.IsAny<DeviationReport>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_MapsAllowedFields_WhenReportExists()
    {
        var createdAt = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);
        var report = new DeviationReport
        {
            Id = 9, BookingId = 2, ReportedByUserId = 3, CreatedAt = createdAt, DeviationDuration = 10
        };
        _repository.Setup(repository => repository.GetByIdAsync(9)).ReturnsAsync(report);
        _repository.Setup(repository => repository.UpdateAsync(report)).Returns(Task.CompletedTask);

        await _service.UpdateAsync(9, new DeviationReportUpdateDto { DeviationDuration = 25 });

        Assert.Equal(25, report.DeviationDuration);
        Assert.Equal(9, report.Id);
        Assert.Equal(2, report.BookingId);
        Assert.Equal(3, report.ReportedByUserId);
        Assert.Equal(createdAt, report.CreatedAt);
        _repository.Verify(repository => repository.UpdateAsync(report), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_DoesNotUpdate_WhenReportDoesNotExist()
    {
        _repository.Setup(repository => repository.GetByIdAsync(404)).ReturnsAsync((DeviationReport?)null);

        await _service.UpdateAsync(404, new DeviationReportUpdateDto { DeviationDuration = 25 });

        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<DeviationReport>()), Times.Never);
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
