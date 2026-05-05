using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.GapController
{
    public class GetAll: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItReturnsStatusCode200WithGaps() 
		{
			// Arrange
			Mock<IGapService> gapService = new();
			Controllers.GapController controller = new Controllers.GapController(CreateLogger<Controllers.GapController>().Object,
                gapService.Object);

			gapService.Setup(s => s.GetAll()).ReturnsAsync(new List<Gap> { new() });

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
            Mock<IGapService> gapService = new();
            Controllers.GapController controller = new Controllers.GapController(CreateLogger<Controllers.GapController>().Object,
                gapService.Object);

            gapService.Setup(s => s.GetAll()).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.GetAll();

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(417);
			((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Unable to get gaps.");
        }

        #endregion
    }
}
