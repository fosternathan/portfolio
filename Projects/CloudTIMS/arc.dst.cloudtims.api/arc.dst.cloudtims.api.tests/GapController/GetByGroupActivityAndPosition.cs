using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.GapController
{
    public class GetByGroupActivityAndPosition: TestBase
    {
		#region Test Methods

		[Theory]
		[InlineData(0)]
		[InlineData(-1)]
		public async void ItReturnsStatusCode400IfGroupIdIsInvalid(int groupId) 
		{
			// Arrange
			Controllers.GapController controller = new Controllers.GapController(CreateLogger<Controllers.GapController>().Object,
				new Mock<IGapService>().Object);

			// Act
			IActionResult result = await controller.GetByGroupActivityAndPosition(groupId, 0, 0);

			// Assert
			result.Should().NotBeNull();

			ObjectResult objectResult = (ObjectResult)result;
			objectResult!.StatusCode.Should().Be(400);
			((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Group id must be greater than 0.");
		}

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async void ItReturnsStatusCode400IfActivityIdIsInvalid(int activityId)
        {
            // Arrange
            Controllers.GapController controller = new Controllers.GapController(CreateLogger<Controllers.GapController>().Object,
                new Mock<IGapService>().Object);

            // Act
            IActionResult result = await controller.GetByGroupActivityAndPosition(2, activityId, 0);

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(400);
            ((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Activity id must be greater than 0.");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async void ItReturnsStatusCode400IfPositionIdIsInvalid(int positionId)
        {
            // Arrange
            Controllers.GapController controller = new Controllers.GapController(CreateLogger<Controllers.GapController>().Object,
                new Mock<IGapService>().Object);

            // Act
            IActionResult result = await controller.GetByGroupActivityAndPosition(2, null, positionId);

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(400);
            ((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Position id must be greater than 0.");
        }

        [Fact]
        public async void ItReturnsStatusCode200WithGap()
        {
            // Arrange
            Mock<IGapService> gapService = new();
            Controllers.GapController controller = new Controllers.GapController(CreateLogger<Controllers.GapController>().Object,
                gapService.Object);

            gapService.Setup(s => s.GetByGroupActivityAndPosition(2, null, 3)).ReturnsAsync(new Gap());

            // Act
            IActionResult result = await controller.GetByGroupActivityAndPosition(2, null, 3);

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
            Mock<IGapService> gapService = new();
            Controllers.GapController controller = new Controllers.GapController(CreateLogger<Controllers.GapController>().Object,
                gapService.Object);

            gapService.Setup(s => s.GetByGroupActivityAndPosition(2, null, 3)).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.GetByGroupActivityAndPosition(2, null, 3);

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(417);
            ((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Unable to get gap with group id '2', activity id '-1' and position id '3'.");
        }

        #endregion
    }
}
