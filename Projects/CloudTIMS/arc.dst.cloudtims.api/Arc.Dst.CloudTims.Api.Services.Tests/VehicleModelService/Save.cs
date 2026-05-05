using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Exceptions;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.VehicleModelService
{
    public class Save: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItThrowsExceptionIfVehicleToSaveIsNull()
        {
            // Arrange
            IVehicleModelService service = new Services.VehicleModelService(CreateLogger<Services.VehicleModelService>().Object, new Mock<ICloudTimsUnitOfWork>().Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            // Act
#pragma warning disable CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
            Func<Task> act = async () => await service.Save(null);
#pragma warning restore CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed

            // Assert
            await act.Should().ThrowAsync<ArgumentNullException>();
        }

        [Fact]
        public async void ItThrowsExceptionIfVehicleToSaveAlreadyExists()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleModelRepository> repository) fakes = CreateRepository<IVehicleModelRepository>();
            IVehicleModelService service = new Services.VehicleModelService(CreateLogger<Services.VehicleModelService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByNameAndMakeId<VehicleModel>("Civic", 1)).ReturnsAsync(new VehicleModel());

            // Act
            Func<Task> act = async () => await service.Save(new VehicleModel
            {
                Active = true,
                Name = "Civic",
                MakeId = 1
            });

            // Assert
            await act.Should().ThrowAsync<ExistsAlreadyException>();
        }

        [Fact]
        public async void ItSavesVehicleModel()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleModelRepository> repository) fakes = CreateRepository<IVehicleModelRepository>();
            IVehicleModelService service = new Services.VehicleModelService(CreateLogger<Services.VehicleModelService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            // Act
            await service.Save(new VehicleModel
            {
                Active = true,
                Name = "Civic",
                MakeId = 1
            });

            // Assert
            fakes.repository.Verify(v => v.Save(It.IsAny<Data.Entities.VehicleModel>()), Times.Once());
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleModelRepository> repository) fakes = CreateRepository<IVehicleModelRepository>();
            IVehicleModelService service = new Services.VehicleModelService(CreateLogger<Services.VehicleModelService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.Save(It.IsAny<Data.Entities.VehicleModel>())).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.Save(new VehicleModel
            {
                Active = true,
                Name = "Civic",
                MakeId = 1
            });

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
