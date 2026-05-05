using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.GroupController
{
    public class Save: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItReturnsStatusCode422IfGroupIsInvalid() 
		{
			// Arrange
			Controllers.GroupController controller = new Controllers.GroupController(CreateLogger<Controllers.GroupController>().Object,
				new Mock<IGroupService>().Object);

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
            Mock<IGroupService> groupService = new();
            Controllers.GroupController controller = new Controllers.GroupController(CreateLogger<Controllers.GroupController>().Object,
                groupService.Object);

            // Act
            IActionResult result = await controller.Save(new Group
            {
                Active = true,
                Name = "test"
            });

            // Assert
            result.Should().NotBeNull();
            groupService.Verify(v => v.Save(It.IsAny<Group>()), Times.Once());

            OkResult okResult = (OkResult)result;
            okResult!.StatusCode.Should().Be(200);
        }

        [Fact]
        public async void ItReturnsStatusCode417OnError()
        {
            // Arrange
            Mock<IGroupService> groupService = new();
            Controllers.GroupController controller = new Controllers.GroupController(CreateLogger<Controllers.GroupController>().Object,
                groupService.Object);

            groupService.Setup(s => s.Save(It.IsAny<Group>())).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.Save(new Group
            {
                Active = true,
                Name = "test"
            });

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(417);
            ((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Unable to save group.");
        }

        #endregion
    }
}
