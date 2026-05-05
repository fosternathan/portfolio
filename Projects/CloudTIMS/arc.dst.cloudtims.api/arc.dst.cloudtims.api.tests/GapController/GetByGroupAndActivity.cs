using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.GapController
{
    public class GetByGroupAndActivity: TestBase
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
			IActionResult result = await controller.GetByGroupAndActivity(groupId, 0);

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
            IActionResult result = await controller.GetByGroupAndActivity(2, activityId);

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(400);
            ((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Activity id must be greater than 0.");
        }

        [Fact]
        public async void ItReturnsStatusCode200WithGaps()
        {
            // Arrange
            Mock<IGapService> gapService = new();
            Controllers.GapController controller = new Controllers.GapController(CreateLogger<Controllers.GapController>().Object,
                gapService.Object);

            gapService.Setup(s => s.GetByGroupAndActivity(2, 3)).ReturnsAsync(new List<Gap> {  new() });

            // Act
            IActionResult result = await controller.GetByGroupAndActivity(2, 3);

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

            gapService.Setup(s => s.GetByGroupAndActivity(2, 3)).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.GetByGroupAndActivity(2, 3);

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(417);
            ((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Unable to get gaps with group id '2' and activity id '3'.");
        }

        #endregion
    }
}
