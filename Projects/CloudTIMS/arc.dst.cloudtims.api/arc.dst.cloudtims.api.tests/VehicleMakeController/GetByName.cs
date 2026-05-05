using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.VehicleMakeController
{
    public class GetByName: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItReturns200WithVehicleMake()
        {
            // Arrange
            Mock<IVehicleMakeService> vehicleMakeService = new();
            Controllers.VehicleMakeController controller = new Controllers.VehicleMakeController(CreateLogger<Controllers.VehicleMakeController>().Object,
                vehicleMakeService.Object);

            vehicleMakeService.Setup(s => s.GetByName("Honda")).ReturnsAsync(new VehicleMake());

            // Act
            IActionResult result = await controller.GetByName("Honda");

            // Assert
            result.Should().NotBeNull();
            
            OkObjectResult? okResults = result as OkObjectResult;

            okResults!.StatusCode.Should().Be(200);
            ((VehicleMake?)okResults!.Value).Should().NotBeNull();
        }

        [Fact]
        public async void ItReturnsExpectationFailedOnError()
        {
            // Arrange
            Mock<IVehicleMakeService> vehicleMakeService = new();
            Controllers.VehicleMakeController controller = new Controllers.VehicleMakeController(CreateLogger<Controllers.VehicleMakeController>().Object,
                vehicleMakeService.Object);

            vehicleMakeService.Setup(s => s.GetByName("Honda")).ThrowsAsync(new Exception());

            // Act
            IActionResult results = await controller.GetByName("Honda");

            // Assert
            if (results != null)
            {
                ObjectResult? problemHttpResult = results as ObjectResult;

                problemHttpResult!.StatusCode.Should().Be(417);
                ((ProblemDetails)problemHttpResult!.Value!).Detail.Should().Be("Unable to get vehicle make with name 'Honda'.");
            }
        }

        #endregion
    }
}
