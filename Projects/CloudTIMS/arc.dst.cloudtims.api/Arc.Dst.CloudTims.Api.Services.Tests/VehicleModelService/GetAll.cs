using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.VehicleModelService
{
    public class GetAll: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItReturnsEmptyCollection()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleModelRepository> repository) fakes = CreateRepository<IVehicleModelRepository>();
            IVehicleModelService service = new Services.VehicleModelService(CreateLogger<Services.VehicleModelService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetAll<VehicleModel>()).ReturnsAsync(new List<VehicleModel>());

            // Act
            IList<VehicleModel> results = await service.GetAll();

            // Assert
            results.Should().BeEmpty();
        }

        [Fact]
        public async void ItReturnsVehicleModels()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleModelRepository> repository) fakes = CreateRepository<IVehicleModelRepository>();
            IVehicleModelService service = new Services.VehicleModelService(CreateLogger<Services.VehicleModelService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetAll<VehicleModel>()).ReturnsAsync(new List<VehicleModel> { new(), new() });

            // Act
            IList<VehicleModel> results = await service.GetAll();

            // Assert
            results.Should().NotBeEmpty();
            results.Count.Should().Be(2);
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleModelRepository> repository) fakes = CreateRepository<IVehicleModelRepository>();
            IVehicleModelService service = new Services.VehicleModelService(CreateLogger<Services.VehicleModelService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetAll<VehicleModel>()).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.GetAll();

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
