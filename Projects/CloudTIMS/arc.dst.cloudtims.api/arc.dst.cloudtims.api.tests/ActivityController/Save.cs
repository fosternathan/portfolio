using Arc.Dst.CloudTims.Api.Services.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.ActivityController
{
    public class Save: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItReturnsStatusCode422IfActivityIsInvalid() 
		{
			// Arrange
			Controllers.ActivityController controller = new Controllers.ActivityController(CreateLogger<Controllers.ActivityController>().Object,
				new Mock<IActivityService>().Object);

            // Act
#pragma warning disable CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
            IActionResult result = await controller.Save(null);
#pragma warning restore CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(422);            
        }

        [Fact]
        public async void ItReturnsSatatusCode200OnSuccessfullSave()
        {
            // Arrange
            Mock<IActivityService> activityService = new();
            Controllers.ActivityController controller = new Controllers.ActivityController(CreateLogger<Controllers.ActivityController>().Object,
                activityService.Object);

            // Act
            IActionResult result = await controller.Save(new Services.Models.Activity
            {
                Active = true,
                Name = "Test"
            });

            // Assert
            result.Should().NotBeNull();
            activityService.Verify(v => v.Save(It.IsAny<Services.Models.Activity>()), Times.Once);

            OkResult okResult = (OkResult)result;
            okResult!.StatusCode.Should().Be(200);
        }

        [Fact]
        public async void ItReturnsStatusCode417OnError()
        {
            // Arrange
            Mock<IActivityService> activityService = new();
            Controllers.ActivityController controller = new Controllers.ActivityController(CreateLogger<Controllers.ActivityController>().Object,
                activityService.Object);

            activityService.Setup(s => s.Save(It.IsAny<Services.Models.Activity>())).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.Save(new Services.Models.Activity
            {
                Active = true,
                Name = "Test"
            });

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(417);
            ((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Unable to save activity.");
        }

        #endregion
    }
}
