using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.VehicleColorController
{
    public class GetByCodeAndName: TestBase
    {
        #region Test Methods

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public async void ItReturnsStatusCode400IfCodeIsInvalid(string? code)
        {
            // Arrange
            Controllers.VehicleColorController controller = new Controllers.VehicleColorController(CreateLogger<Controllers.VehicleColorController>().Object,
                new Mock<IVehicleColorService>().Object);

            // Act
            IActionResult result = await controller.GetByCodeAndName(code!, "test");

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(400);
            ((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Code is required.");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public async void ItReturnsStatusCode400IfNameIsInvalid(string? name)
        {
            // Arrange
            Controllers.VehicleColorController controller = new Controllers.VehicleColorController(CreateLogger<Controllers.VehicleColorController>().Object,
                new Mock<IVehicleColorService>().Object);

            // Act
            IActionResult result = await controller.GetByCodeAndName("Bl", name!);

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(400);
            ((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Name is required.");
        }

        [Fact]
        public async void ItReturnsStatusCode200AndVehicleColor()
        {
            // Arrange
            Mock<IVehicleColorService> vehicleColorService = new();
            Controllers.VehicleColorController controller = new Controllers.VehicleColorController(CreateLogger<Controllers.VehicleColorController>().Object,
                vehicleColorService.Object);

            vehicleColorService.Setup(s => s.GetByCodeAndName("Bl", "Blue")).ReturnsAsync(new VehicleColor());

            // Act
            IActionResult result = await controller.GetByCodeAndName("Bl", "Blue");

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
            Controllers.VehicleColorController controller = new Controllers.VehicleColorController(CreateLogger<Controllers.VehicleColorController>().Object,
                vehicleColorService.Object);

            vehicleColorService.Setup(s => s.GetByCodeAndName("Bl", "Blue")).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.GetByCodeAndName("Bl", "Blue");

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(417);
            ((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Unable to get vehicle color.");
        }

        #endregion
    }
}
