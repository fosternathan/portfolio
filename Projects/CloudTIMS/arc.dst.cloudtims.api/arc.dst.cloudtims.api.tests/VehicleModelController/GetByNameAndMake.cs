using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.VehicleModelController
{
    public class GetByNameAndMake: TestBase
    {
        #region Test Methods

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async void ItReturnsStatusCode400IfNameIsInvalid(string? name)
        {
            // Arrange
            Controllers.VehicleModelController controller = new Controllers.VehicleModelController(CreateLogger<Controllers.VehicleModelController>().Object,
                new Mock<IVehicleModelService>().Object);

            // Act
            IActionResult result = await controller.GetByNameAndMake(name!, 0);

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(400);
            ((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Name is required.");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async void ItReturnsStatusCode400IfMakeIdIsInvalid(int makeId)
        {
            // Arrange
            Controllers.VehicleModelController controller = new Controllers.VehicleModelController(CreateLogger<Controllers.VehicleModelController>().Object,
                new Mock<IVehicleModelService>().Object);

            // Act
            IActionResult result = await controller.GetByNameAndMake("Civic", makeId);

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(400);
            ((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Make id must be greater than 0.");
        }

        [Fact]
        public async void ItReturnsStatusCode200WithVehicleModel()
        {
            // Arrange
            Mock<IVehicleModelService> vehicleModelService = new();
            Controllers.VehicleModelController controller = new Controllers.VehicleModelController(CreateLogger<Controllers.VehicleModelController>().Object,
                vehicleModelService.Object);

            vehicleModelService.Setup(s => s.GetByNameAndMake("Civic", 1)).ReturnsAsync(new VehicleModel());

            // Act
            IActionResult result = await controller.GetByNameAndMake("Civic", 1);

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
            Mock<IVehicleModelService> vehicleModelService = new();
            Controllers.VehicleModelController controller = new Controllers.VehicleModelController(CreateLogger<Controllers.VehicleModelController>().Object,
                vehicleModelService.Object);

            vehicleModelService.Setup(s => s.GetByNameAndMake("Civic", 1)).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.GetByNameAndMake("Civic", 1);

            // Assert
            result.Should().NotBeNull();

            ObjectResult okResult = (ObjectResult)result;
            okResult!.StatusCode.Should().Be(417);
            ((ProblemDetails)okResult!.Value!).Detail.Should().Be("Unable to retrieve vehicle model.");
        }

        #endregion
    }
}
