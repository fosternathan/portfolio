using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.PositionController
{
    public class GetAll: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItReturnsStatusCode200WithPositions() 
		{
			// Arrange
			Mock<IPositionService> positionService = new();
			Controllers.PositionController controller = new Controllers.PositionController(CreateLogger<Controllers.PositionController>().Object,
				positionService.Object);

			positionService.Setup(s => s.GetAll()).ReturnsAsync(new List<Position> { new() }); 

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
            Mock<IPositionService> positionService = new();
            Controllers.PositionController controller = new Controllers.PositionController(CreateLogger<Controllers.PositionController>().Object,
                positionService.Object);

            positionService.Setup(s => s.GetAll()).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.GetAll();

            // Assert
            result.Should().NotBeNull();

			ObjectResult objectResult = (ObjectResult)result;
			objectResult!.StatusCode.Should().Be(417);
			((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Unable to get positions.");
        }

        #endregion
    }
}
