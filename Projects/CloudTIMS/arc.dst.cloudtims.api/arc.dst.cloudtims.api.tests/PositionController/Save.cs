using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.PositionController
{
    public class Save: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItReturnsStatusCode422IfPositionIsInvalid() 
		{
			// Arrange
			Controllers.PositionController controller = new Controllers.PositionController(CreateLogger<Controllers.PositionController>().Object,
				new Mock<IPositionService>().Object);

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
		public async void ItReturnsStatusCode200IfSaveSuccessfull()
		{
			// Arrange
			Mock<IPositionService> positionService = new();
            Controllers.PositionController controller = new Controllers.PositionController(CreateLogger<Controllers.PositionController>().Object,
                positionService.Object);

            // Act
            IActionResult result = await controller.Save(new Position 
			{ 
				Active = true,
				Name = "Test"
			});

			// Assert
			result.Should().NotBeNull();
            positionService.Verify(v => v.Save(It.IsAny<Position>()), Times.Once);

			OkResult okResult = (OkResult)result;
            okResult!.StatusCode.Should().Be(200);
        }

        [Fact]
        public async void ItReturnsStatusCode417OnError()
        {
            // Arrange
            Mock<IPositionService> positionService = new();
            Controllers.PositionController controller = new Controllers.PositionController(CreateLogger<Controllers.PositionController>().Object,
                positionService.Object);

            positionService.Setup(s => s.Save(It.IsAny<Position>())).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.Save(new Position
            {
                Active = true,
                Name = "Test"
            });

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(417);
            ((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Unable to save position.");
        }

        #endregion
    }
}
