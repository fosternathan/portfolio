using Arc.Dst.CloudTims.Api.Services.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.ActivityController
{
    public class GetByCodeAndName:TestBase
    {
		#region Test Methods

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData(" ")]
		public async void ItReturnsStatusCode400IfCodeIsInvalid(string? code) 
		{
			// Arrange
			Controllers.ActivityController controller = new Controllers.ActivityController(CreateLogger<Controllers.ActivityController>().Object,
				new Mock<IActivityService>().Object);

			// Act
			IActionResult result = await controller.GetByCodeAndName(code!, "name");

			// Assert
			result.Should().NotBeNull();

			ObjectResult objectResult = (ObjectResult)result;
			objectResult!.StatusCode.Should().Be(400);
			((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Code is required to get by code and name.");
		}

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async void ItReturnsStatusCode400IfNameIsInvalid(string? name)
        {
            // Arrange
            Controllers.ActivityController controller = new Controllers.ActivityController(CreateLogger<Controllers.ActivityController>().Object,
                new Mock<IActivityService>().Object);

            // Act
            IActionResult result = await controller.GetByCodeAndName("code", name!);

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(400);
            ((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Name is required to get by code and name.");
        }

        [Fact]
        public async void ItReturnsStatusCode200AndActivity()
        {
            // Arrange
            Mock<IActivityService> activityService = new();
            Controllers.ActivityController controller = new Controllers.ActivityController(CreateLogger<Controllers.ActivityController>().Object,
                activityService.Object);

            activityService.Setup(s => s.GetByCodeAndName("code", "name")).ReturnsAsync(new Services.Models.Activity());

            // Act
            IActionResult result = await controller.GetByCodeAndName("code", "name");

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
            Mock<IActivityService> activityService = new();
            Controllers.ActivityController controller = new Controllers.ActivityController(CreateLogger<Controllers.ActivityController>().Object,
                activityService.Object);

            activityService.Setup(s => s.GetByCodeAndName("code", "name")).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.GetByCodeAndName("code", "name");

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(417);
            ((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Unable to retrieve activity with code 'code' and name 'name'.");
        }

        #endregion
    }
}
