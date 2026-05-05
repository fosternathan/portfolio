using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.PositionController
{
    public class GetByCode: TestBase
    {
		#region Test Methods

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData("  ")]
		public async void ItReturnsStatusCode400IfCodeIsInvalid(string? code) 
		{
			// Arrange
			Controllers.PositionController controller = new Controllers.PositionController(CreateLogger<Controllers.PositionController>().Object,
				new Mock<IPositionService>().Object);

			// Act
			IActionResult result = await controller.GetByCode(code!);

			// Assert
			result.Should().NotBeNull();

			ObjectResult objectResult = (ObjectResult)result;
			objectResult!.StatusCode.Should().Be(400);
			((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Code is required to get position by code.");
		}

		[Fact]
		public async void ItReturnsStatusCode200AndPosition()
		{
			// Arrange
			Mock<IPositionService> positionService = new Mock<IPositionService>();
            Controllers.PositionController controller = new Controllers.PositionController(CreateLogger<Controllers.PositionController>().Object,
                positionService.Object);

			positionService.Setup(s => s.GetByCode("test")).ReturnsAsync(new Position());

			// Act
			IActionResult result = await controller.GetByCode("test");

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
            Mock<IPositionService> positionService = new Mock<IPositionService>();
            Controllers.PositionController controller = new Controllers.PositionController(CreateLogger<Controllers.PositionController>().Object,
                positionService.Object);

            positionService.Setup(s => s.GetByCode("test")).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.GetByCode("test");

            // Assert
            result.Should().NotBeNull();

			ObjectResult objectResult = (ObjectResult)result;
			objectResult!.StatusCode.Should().Be(417);
			((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Unable to get position with code 'test'.");
        }

        #endregion
    }
}
