using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.VehicleColorService
{
    public class GetByColorAndName: TestBase
    {
		#region Test Methods

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData(" ")]
		public async void ItThrowsExceptionIfCodeIsInvalid(string? code) 
		{
			// Arrange
			IVehicleColorService service = new Services.VehicleColorService(CreateLogger<Services.VehicleColorService>().Object, new Mock<ICloudTimsUnitOfWork>().Object,
				new Mock<ISecurityService>().Object, CreateMapper());

			// Act
			Func<Task> act = async () => await service.GetByCodeAndName(code!, "test");

			// Assert
			await act.Should().ThrowAsync<ArgumentException>();
		}

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async void ItThrowsExceptionIfNameIsInvalid(string? name)
        {
            // Arrange
            IVehicleColorService service = new Services.VehicleColorService(CreateLogger<Services.VehicleColorService>().Object, new Mock<ICloudTimsUnitOfWork>().Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await service.GetByCodeAndName("BL", name!);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>();
        }

        [Fact]
        public async void ItReturnsNullIfNoVehicleColors()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleColorRepository> repository) fakes = CreateRepository<IVehicleColorRepository>();
            IVehicleColorService service = new Services.VehicleColorService(CreateLogger<Services.VehicleColorService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByCodeAndName<VehicleColor>("BL", "Blue")).ReturnsAsync((VehicleColor?)null);

            // Act
            VehicleColor? result = await service.GetByCodeAndName("BL", "Blue");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async void ItReturnsVehicleColor()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleColorRepository> repository) fakes = CreateRepository<IVehicleColorRepository>();
            IVehicleColorService service = new Services.VehicleColorService(CreateLogger<Services.VehicleColorService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByCodeAndName<VehicleColor>("BL", "Blue")).ReturnsAsync(new VehicleColor());

            // Act
            VehicleColor? result = await service.GetByCodeAndName("BL", "Blue");

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleColorRepository> repository) fakes = CreateRepository<IVehicleColorRepository>();
            IVehicleColorService service = new Services.VehicleColorService(CreateLogger<Services.VehicleColorService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByCodeAndName<VehicleColor>("BL", "Blue")).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.GetByCodeAndName("BL", "Blue");

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
