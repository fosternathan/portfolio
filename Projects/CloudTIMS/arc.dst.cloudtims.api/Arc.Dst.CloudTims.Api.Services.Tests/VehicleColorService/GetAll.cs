using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.VehicleColorService
{
    public class GetAll: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItReturnsEmptyCollection() 
		{
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleColorRepository> repository) fakes = CreateRepository<IVehicleColorRepository>();
            IVehicleColorService service = new Services.VehicleColorService(CreateLogger<Services.VehicleColorService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetAll<VehicleColor>()).ReturnsAsync(new List<VehicleColor>());

            // Act
            IList<VehicleColor> results = await service.GetAll();

			// Assert
			results.Should().BeEmpty();
		}

		[Fact]
		public async void ItReturnsVehicleColors()
		{
			// Arrange
			(Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleColorRepository> repository) fakes = CreateRepository<IVehicleColorRepository>();
			IVehicleColorService service = new Services.VehicleColorService(CreateLogger<Services.VehicleColorService>().Object, fakes.unitOfWork.Object,
				new Mock<ISecurityService>().Object, CreateMapper());

			fakes.repository.Setup(s => s.GetAll<VehicleColor>()).ReturnsAsync(new List<VehicleColor> { new(), new() });

            // Act
            IList<VehicleColor> results = await service.GetAll();

            // Assert
            results.Should().NotBeEmpty();
			results.Count.Should().Be(2);
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IVehicleColorRepository> repository) fakes = CreateRepository<IVehicleColorRepository>();
            IVehicleColorService service = new Services.VehicleColorService(CreateLogger<Services.VehicleColorService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetAll<VehicleColor>()).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.GetAll();

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
