using AutoMapper;
using BLL.Services;
using DAL.Data;
using DAL.Repositories;
using DTO;
using Microsoft.AspNetCore.Http;
using Moq;

namespace ChargeMe.Tests.Services;

public class ChargingStationServiceImageTests
{
    private readonly Mock<IChargingStationRepository> _chargingStationRepository = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly Mock<IImageService> _imageService = new();

    [Fact]
    public async Task AddAsync_SavesImageAndAssignsSavedFileName()
    {
        var imageFile = new Mock<IFormFile>().Object;
        var dto = new ChargingStationPostDto { ImageFile = imageFile };
        var station = new ChargingStation();
        var addedStation = new ChargingStation();
        _mapper.Setup(mapper => mapper.Map<ChargingStation>(dto)).Returns(station);
        _imageService.Setup(service => service.SaveAsync(imageFile)).ReturnsAsync("new-image.jpg");
        _chargingStationRepository
            .Setup(repository => repository.AddAsync(station))
            .Callback<ChargingStation>(value => addedStation = value)
            .Returns(Task.CompletedTask);
        var service = CreateService();

        await service.AddAsync(dto);

        Assert.Equal("new-image.jpg", addedStation.Image);
        _imageService.Verify(imageService => imageService.SaveAsync(imageFile), Times.Once);
        _chargingStationRepository.Verify(repository => repository.AddAsync(station), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WithNewImage_SavesNewImageAndDeletesOldImageAfterUpdate()
    {
        var imageFile = new Mock<IFormFile>().Object;
        var dto = new ChargingStationUpdateDto { ImageFile = imageFile };
        var station = new ChargingStation { Image = "old-image.jpg" };
        var sequence = new MockSequence();
        _chargingStationRepository.Setup(repository => repository.GetByIdAsync(1)).ReturnsAsync(station);
        _imageService
            .InSequence(sequence)
            .Setup(imageService => imageService.SaveAsync(imageFile))
            .ReturnsAsync("new-image.jpg");
        _chargingStationRepository
            .InSequence(sequence)
            .Setup(repository => repository.UpdateAsync(station))
            .Returns(Task.CompletedTask);
        _imageService
            .InSequence(sequence)
            .Setup(imageService => imageService.Delete("old-image.jpg"));
        var service = CreateService();

        await service.UpdateAsync(1, dto);

        Assert.Equal("new-image.jpg", station.Image);
        _imageService.Verify(imageService => imageService.SaveAsync(imageFile), Times.Once);
        _chargingStationRepository.Verify(repository => repository.UpdateAsync(station), Times.Once);
        _imageService.Verify(imageService => imageService.Delete("old-image.jpg"), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_DeletesImageAfterStationDeletion()
    {
        var station = new ChargingStation { Image = "station-image.jpg" };
        var sequence = new MockSequence();
        _chargingStationRepository.Setup(repository => repository.GetByIdAsync(1)).ReturnsAsync(station);
        _chargingStationRepository
            .InSequence(sequence)
            .Setup(repository => repository.DeleteAsync(1))
            .ReturnsAsync(true);
        _imageService
            .InSequence(sequence)
            .Setup(imageService => imageService.Delete("station-image.jpg"));
        var service = CreateService();

        var deleted = await service.DeleteAsync(1);

        Assert.True(deleted);
        _chargingStationRepository.Verify(repository => repository.DeleteAsync(1), Times.Once);
        _imageService.Verify(imageService => imageService.Delete("station-image.jpg"), Times.Once);
    }

    private ChargingStationService CreateService()
    {
        return new ChargingStationService(
            _chargingStationRepository.Object,
            _mapper.Object,
            _imageService.Object);
    }
}
