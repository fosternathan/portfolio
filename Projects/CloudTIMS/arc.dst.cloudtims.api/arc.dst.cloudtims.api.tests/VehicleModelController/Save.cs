using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.VehicleModelController
{
    public class Save: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItReturnsStatusCode422IfVehicleModelisInvalid()
        {
            // Arrange
            Controllers.VehicleModelController controller = new Controllers.VehicleModelController(CreateLogger<Controllers.VehicleModelController>().Object,
                new Mock<IVehicleModelService>().Object);

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            IActionResult result = await controller.Save(null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(422);
        }

        [Fact]
        public async void ItReturnsStatusCode200OnSuccessfulSave()
        {
            // Arrange
            Mock<IVehicleModelService> vehicleModelService = new();
            Controllers.VehicleModelController controller = new Controllers.VehicleModelController(CreateLogger<Controllers.VehicleModelController>().Object,
                vehicleModelService.Object);

            // Act
            IActionResult result = await controller.Save(new VehicleModel());

            // Assert
            result.Should().NotBeNull();
            vehicleModelService.Verify(v => v.Save(It.IsAny<VehicleModel>()), Times.Once);

            OkResult okResult = (OkResult)result;
            okResult!.StatusCode.Should().Be(200);
        }

        [Fact]
        public async void ItReturnsStatusCode417OnError()
        {
            // Arrange
            Mock<IVehicleModelService> vehicleModelService = new();
            Controllers.VehicleModelController controller = new Controllers.VehicleModelController(CreateLogger<Controllers.VehicleModelController>().Object,
                vehicleModelService.Object);

            vehicleModelService.Setup(s => s.Save(It.IsAny<VehicleModel>())).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.Save(new VehicleModel());

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(417);
            ((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Unable to save vehicle model.");
        }

        #endregion
    }
}
