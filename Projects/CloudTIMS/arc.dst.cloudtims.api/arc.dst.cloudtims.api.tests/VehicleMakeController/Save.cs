using Arc.Dst.CloudTims.Api.Services.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.VehicleMakeController
{
    public class Save: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItReturnsStatusCode422IfModelIsInvalid()
        {
            // Arrange
            Controllers.VehicleMakeController controller = new Controllers.VehicleMakeController(CreateLogger<Controllers.VehicleMakeController>().Object,
                new Mock<IVehicleMakeService>().Object);

            // Act
#pragma warning disable CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
            IActionResult result = await controller.Save(null);
#pragma warning restore CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;

            objectResult!.StatusCode.Should().Be(422);
        }

        [Fact]
        public async void ItReturnsStatus200WhenSaved()
        {
            // Arrange
            Mock<IVehicleMakeService> vehicleMakeService = new();
            Controllers.VehicleMakeController controller = new Controllers.VehicleMakeController(CreateLogger<Controllers.VehicleMakeController>().Object,
                vehicleMakeService.Object);

            // Act
            IActionResult result = await controller.Save(new Services.Models.VehicleMake {  Active = true, Name = "Honda" });

            // Assert
            result.Should().NotBeNull();
            vehicleMakeService.Verify(v => v.Save(It.IsAny<Services.Models.VehicleMake>()), Times.Once);

            OkResult okResult = (OkResult)result;

            okResult!.StatusCode.Should().Be(200);
        }

        [Fact]
        public async void ItReturnsStatus417OnError()
        {
            // Arrange
            Mock<IVehicleMakeService> vehicleMakeService = new();
            Controllers.VehicleMakeController controller = new Controllers.VehicleMakeController(CreateLogger<Controllers.VehicleMakeController>().Object,
                vehicleMakeService.Object);

            vehicleMakeService.Setup(s => s.Save(It.IsAny<Services.Models.VehicleMake>())).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.Save(new Services.Models.VehicleMake { Active = true, Name = "Honda" });

            // Assert
            result.Should().NotBeNull();

            ObjectResult? problemHttpResult = result as ObjectResult;

            problemHttpResult!.StatusCode.Should().Be(417);
            ((ProblemDetails)problemHttpResult!.Value!).Detail.Should().Be("Unable to save vehicle make.");
        }

        #endregion
    }
}
