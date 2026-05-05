using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.VehicleModelService
{
    public class GetByNameAndMake: TestBase
    {
		#region Test Methods

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData(" ")]
		public async void ItThrowsExceptionIfNameIsInvalid(string? name) 
		{
			// Arrange
			IVehicleModelService service = new Services.VehicleModelService(CreateLogger<Services.VehicleModelService>().Object, new Mock<ICloudTimsUnitOfWork>().Object,
				new Mock<ISecurityService>().Object, CreateMapper());

			// Act
			Func<Task> act = async () => await service.GetByNameAndMake(name!, 0);

			// Assert
			await act.Should().ThrowAsync<ArgumentException>();
		}

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async void ItThrowsExceptionIfMakeIdIsInvalid(int makeId)
        {
            // Arrange
            IVehicleModelService service = new Services.VehicleModelService(CreateLogger<Services.VehicleModelService>().Object, new Mock<ICloudTimsUnitOfWork>().Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await service.GetByNameAndMake("Civic", makeId);

            // Assert
            await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
        }

        [Fact]
        public async void ItReturnsNullIfNoResults()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleModelRepository> repository) fakes = CreateRepository<IVehicleModelRepository>();
            IVehicleModelService service = new Services.VehicleModelService(CreateLogger<Services.VehicleModelService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            // Act
            VehicleModel? result = await service.GetByNameAndMake("Civic", 1);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async void ItReturnsVehicleModel()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleModelRepository> repository) fakes = CreateRepository<IVehicleModelRepository>();
            IVehicleModelService service = new Services.VehicleModelService(CreateLogger<Services.VehicleModelService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByNameAndMakeId<VehicleModel>("Civic", 1)).ReturnsAsync(new VehicleModel { Id = 1 });

            // Act
            VehicleModel? result = await service.GetByNameAndMake("Civic", 1);

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleModelRepository> repository) fakes = CreateRepository<IVehicleModelRepository>();
            IVehicleModelService service = new Services.VehicleModelService(CreateLogger<Services.VehicleModelService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByNameAndMakeId<VehicleModel>("Civic", 1)).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.GetByNameAndMake("Civic", 1);

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
