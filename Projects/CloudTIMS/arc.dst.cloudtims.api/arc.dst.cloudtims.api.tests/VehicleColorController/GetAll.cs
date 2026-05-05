using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.VehicleColorController
{
    public class GetAll: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItReturnsStatusCode200AndVehicleColors()
        {
            // Arrange
            Mock<IVehicleColorService> vehicleColorService = new();
            Controllers.VehicleColorController controller = new(CreateLogger<Controllers.VehicleColorController>().Object,
                vehicleColorService.Object);

            vehicleColorService.Setup(s => s.GetAll()).ReturnsAsync(new List<VehicleColor> { new() });

            // Act
            IActionResult result = await controller.GetAll();

            // Assert
            result.Should().NotBeNull();

            OkObjectResult okResult = (OkObjectResult)result;
            okResult!.StatusCode.Should().Be(200);
            okResult!.Value.Should().NotBeNull();
        }

        [Fact]
        public async void ItReturnsStatusCode417OnError()
        {
            // Arrange
            Mock<IVehicleColorService> vehicleColorService = new();
            Controllers.VehicleColorController controller = new(CreateLogger<Controllers.VehicleColorController>().Object,
                vehicleColorService.Object);

            vehicleColorService.Setup(s => s.GetAll()).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.GetAll();

            // Assert
            result.Should().NotBeNull();

            ObjectResult problemHttpResult = (ObjectResult)result;
            problemHttpResult!.StatusCode.Should().Be(417); 
            ((ProblemDetails)problemHttpResult!.Value!).Detail.Should().Be("Unable to retrieve vehicle colors.");
        }

        #endregion
    }
}
