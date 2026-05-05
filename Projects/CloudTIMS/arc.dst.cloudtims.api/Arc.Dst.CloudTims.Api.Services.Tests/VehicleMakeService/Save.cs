using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Exceptions;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.VehicleMakeService
{
    public class Save: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItThrowsExceptionIfVehicleMakeToSaveIsNull() 
		{
			// Arrange
			(Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleMakeRepository> repository) fakes = CreateRepository<IVehicleMakeRepository>();
			IVehicleMakeService service = new Services.VehicleMakeService(CreateLogger<Services.VehicleMakeService>().Object, fakes.unitOfWork.Object,
				new Mock<ISecurityService>().Object, CreateMapper());

			// Act
			Func<Task> act = async () => await service.Save(null);
			
			// Assert
			await act.Should().ThrowAsync<ArgumentNullException>();
		}

		[Fact]
		public async void ItThrowsExceptionIfNameAlreadyExists()
		{
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleMakeRepository> repository) fakes = CreateRepository<IVehicleMakeRepository>();
            IVehicleMakeService service = new Services.VehicleMakeService(CreateLogger<Services.VehicleMakeService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

			fakes.repository.Setup(s => s.GetByName<VehicleMake>("Honda")).ReturnsAsync(new VehicleMake());

            // Act
            Func<Task> act = async () => await service.Save(new VehicleMake
			{
				Name = "Honda"
			});

            // Assert
            await act.Should().ThrowAsync<ExistsAlreadyException>();
        }

		[Fact]
		public async void ItSaveVehicleMake()
		{
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleMakeRepository> repository) fakes = CreateRepository<IVehicleMakeRepository>();
            IVehicleMakeService service = new Services.VehicleMakeService(CreateLogger<Services.VehicleMakeService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            // Act
            await service.Save(new VehicleMake
            {
                Name = "Honda"
            });

			// Assert
			fakes.repository.Verify(v => v.Save(It.IsAny<Data.Entities.VehicleMake>()), Times.Once());
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleMakeRepository> repository) fakes = CreateRepository<IVehicleMakeRepository>();
            IVehicleMakeService service = new Services.VehicleMakeService(CreateLogger<Services.VehicleMakeService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.Save(It.IsAny<Data.Entities.VehicleMake>())).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.Save(new VehicleMake
            {
                Name = "Honda"
            });

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
