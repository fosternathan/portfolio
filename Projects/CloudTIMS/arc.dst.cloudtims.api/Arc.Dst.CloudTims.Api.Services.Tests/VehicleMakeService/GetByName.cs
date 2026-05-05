using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.VehicleMakeService
{
    public class GetByName: TestBase
    {
		#region Test Methods

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData(" ")]
		public async void ItThrowsExceptionIfNameIsInvalid(string? name) 
		{
			// Arrange
			IVehicleMakeService service = new Services.VehicleMakeService(CreateLogger<Services.VehicleMakeService>().Object, new Mock<ICloudTimsUnitOfWork>().Object,
				new Mock<ISecurityService>().Object, CreateMapper());

			// Act
			Func<Task> act = async () => await service.GetByName(name!);			
			
			// Assert
			await act.Should().ThrowAsync<ArgumentException>();
		}

		[Fact]
		public async void ItReturnsNullIfNoVehicleMakesWithName()
		{
			// Arrange
			(Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleMakeRepository> repository) fakes = CreateRepository<IVehicleMakeRepository>();
            IVehicleMakeService service = new Services.VehicleMakeService(CreateLogger<Services.VehicleMakeService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

			// Act
			VehicleMake? result = await service.GetByName("Honda");

			// Assert
			result.Should().BeNull();
        }

		[Fact]
		public async void ItReturnsVehicleMake()
		{
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleMakeRepository> repository) fakes = CreateRepository<IVehicleMakeRepository>();
            IVehicleMakeService service = new Services.VehicleMakeService(CreateLogger<Services.VehicleMakeService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

			fakes.repository.Setup(s => s.GetByName<VehicleMake>("Honda")).ReturnsAsync(new VehicleMake());

            // Act
            VehicleMake? result = await service.GetByName("Honda");

            // Assert
            result.Should().NotBeNull();
        }

		[Fact]
		public async void ItThrowsExceptionOnError()
		{
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleMakeRepository> repository) fakes = CreateRepository<IVehicleMakeRepository>();
            IVehicleMakeService service = new Services.VehicleMakeService(CreateLogger<Services.VehicleMakeService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

			fakes.repository.Setup(s => s.GetByName<VehicleMake>("Honda")).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.GetByName("Honda");

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
