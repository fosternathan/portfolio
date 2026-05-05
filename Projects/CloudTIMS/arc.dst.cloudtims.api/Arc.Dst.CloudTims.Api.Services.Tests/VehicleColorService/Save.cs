using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Exceptions;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.VehicleColorService
{
    public class Save: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItThrowsExceptionIfVehicleToSaveIsNull()
        {
            // Arrange
            IVehicleColorService service = new Services.VehicleColorService(CreateLogger<Services.VehicleColorService>().Object, new Mock<ICloudTimsUnitOfWork>().Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            Func<Task> act = async () => await service.Save(null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            await act.Should().ThrowAsync<ArgumentNullException>();
        }

        [Fact]
        public async void ItThrowsExceptionIfCodeAndNameExists()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleColorRepository> repository) fakes = CreateRepository<IVehicleColorRepository>();
            IVehicleColorService service = new Services.VehicleColorService(CreateLogger<Services.VehicleColorService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByCodeAndName<VehicleColor>("BL", "Blue")).ReturnsAsync(new VehicleColor());

            // Act
            Func<Task> act = async () => await service.Save(new VehicleColor()
            {
                Active = true,
                Code = "BL",
                Name = "Blue"
            });

            // Assert
            await act.Should().ThrowAsync<ExistsAlreadyException>();
        }

        [Fact]
        public async void ItSaveVehicleColor()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleColorRepository> repository) fakes = CreateRepository<IVehicleColorRepository>();
            IVehicleColorService service = new Services.VehicleColorService(CreateLogger<Services.VehicleColorService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            // Act
            await service.Save(new VehicleColor()
            {
                Active = true,
                Code = "BL",
                Name = "Blue"
            });

            // Assert
            fakes.repository.Verify(v => v.Save(It.IsAny<Data.Entities.VehicleColor>()), Times.Once());
        }

        [Fact]
        public async void ItThrowsExceptiononError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleColorRepository> repository) fakes = CreateRepository<IVehicleColorRepository>();
            IVehicleColorService service = new Services.VehicleColorService(CreateLogger<Services.VehicleColorService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.Save(It.IsAny<Data.Entities.VehicleColor>())).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.Save(new VehicleColor()
            {
                Active = true,
                Code = "BL",
                Name = "Blue"
            });

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
