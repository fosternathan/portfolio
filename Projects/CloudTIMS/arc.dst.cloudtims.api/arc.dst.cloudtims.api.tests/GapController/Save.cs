using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.GapController
{
    public class Save: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItReturnsStatusCode422IfGapIsInvalid() 
		{
			// Arrange
			Controllers.GapController controller = new Controllers.GapController(CreateLogger<Controllers.GapController>().Object,
				new Mock<IGapService>().Object);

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
        public async void ItReturnsStatusCode200OnSuccessfullSave()
        {
            // Arrange
            Mock<IGapService> gapService = new();
            Controllers.GapController controller = new Controllers.GapController(CreateLogger<Controllers.GapController>().Object,
                gapService.Object);

            // Act
            IActionResult result = await controller.Save(new Gap
            {
                Active = true,
                GroupId = 1,
                PositionId = 1
            });

            // Assert
            result.Should().NotBeNull();
            gapService.Verify(v => v.Save(It.IsAny<Gap>()), Times.Once);

            OkResult okResult = (OkResult)result;
            okResult!.StatusCode.Should().Be(200);
        }

        [Fact]
        public async void ItReturnsStatusCode417OnError()
        {
            // Arrange
            Mock<IGapService> gapService = new();
            Controllers.GapController controller = new Controllers.GapController(CreateLogger<Controllers.GapController>().Object,
                gapService.Object);

            gapService.Setup(s => s.Save(It.IsAny<Gap>())).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.Save(new Gap
            {
                Active = true,
                GroupId = 1,
                PositionId = 1
            });

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(417);
            ((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Unable to save gap.");
        }

        #endregion
    }
}
