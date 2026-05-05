using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.VehicleColorController
{
    public class Save: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItReturnsStatusCode422IfVehicleColorIsInvalid()
        {
            // Arrange
            Controllers.VehicleColorController controller = new Controllers.VehicleColorController(CreateLogger<Controllers.VehicleColorController>().Object,
                new Mock<IVehicleColorService>().Object);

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
        public async void ItReturnsStatusCodeOf200IfSaved()
        {
            // Arrange
            Mock<IVehicleColorService> vehicleColorService = new();
            Controllers.VehicleColorController controller = new Controllers.VehicleColorController(CreateLogger<Controllers.VehicleColorController>().Object,
                vehicleColorService.Object);

            // Act
            IActionResult result = await controller.Save(new VehicleColor());

            // Assert
            result.Should().NotBeNull();
            vehicleColorService.Verify(v => v.Save(It.IsAny<VehicleColor>()), Times.Once);

            OkResult okResult = ((OkResult)result);
            okResult!.StatusCode.Should().Be(200);
        }

        [Fact]
        public async void ItResturnsStatusCode417OnError()
        {
            // Arrange
            Mock<IVehicleColorService> vehicleColorService = new();
            Controllers.VehicleColorController controller = new Controllers.VehicleColorController(CreateLogger<Controllers.VehicleColorController>().Object,
                vehicleColorService.Object);

            vehicleColorService.Setup(s => s.Save(It.IsAny<VehicleColor>())).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.Save(new VehicleColor());

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(417);
            ((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Unable to save vehicle color.");
        }

        #endregion
    }
}
