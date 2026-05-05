using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.VehicleMakeService
{
    public class GetAll: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItReturnsEmptyCollectionIfNoVehicleMakes() 
		{
			// Arrange
			(Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleMakeRepository> repository) fakes = CreateRepository<IVehicleMakeRepository>();
			IVehicleMakeService service = new Services.VehicleMakeService(CreateLogger<Services.VehicleMakeService>().Object, fakes.unitOfWork.Object,
				new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetAll<VehicleMake>()).ReturnsAsync(new List<VehicleMake>());

            // Act
            IList<VehicleMake> results = await service.GetAll();

			// Assert
			results.Should().BeEmpty();
		}

		[Fact]
		public async void ItReturnsVehicleMakes()
		{
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleMakeRepository> repository) fakes = CreateRepository<IVehicleMakeRepository>();
            IVehicleMakeService service = new Services.VehicleMakeService(CreateLogger<Services.VehicleMakeService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

			fakes.repository.Setup(s => s.GetAll<VehicleMake>()).ReturnsAsync(new List<VehicleMake> { new(), new() });

            // Act
            IList<VehicleMake> results = await service.GetAll();

            // Assert
            results.Should().NotBeEmpty();
			results.Count.Should().Be(2);
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleMakeRepository> repository) fakes = CreateRepository<IVehicleMakeRepository>();
            IVehicleMakeService service = new Services.VehicleMakeService(CreateLogger<Services.VehicleMakeService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetAll<VehicleMake>()).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.GetAll();

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
