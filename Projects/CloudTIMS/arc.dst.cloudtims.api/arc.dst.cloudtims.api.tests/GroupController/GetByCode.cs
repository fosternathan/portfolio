using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.GroupController
{
	public class GetByCode : TestBase
	{
		#region Test Methods

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData(" ")]
		public async void ItReturnsStatusCode400IfCodeIsInvalid(string? code)
		{
			// Arrange
			Controllers.GroupController controller = new Controllers.GroupController(CreateLogger<Controllers.GroupController>().Object,
				new Mock<IGroupService>().Object);

			// Act
#pragma warning disable IDE0059 // Unnecessary assignment of a value
			IActionResult result = await controller.GetByCode(null);
#pragma warning restore IDE0059 // Unnecessary assignment of a value

			// Assert
			result.Should().NotBeNull();

			ObjectResult objectResult = ((ObjectResult)result);
			objectResult!.StatusCode.Should().Be(400);
			((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Code is required to get group by code.");
		}

		[Fact]
		public async void ItReturnsStatusCode200WithGroup()
		{
			// Arrange
			Mock<IGroupService> groupService = new();
			Controllers.GroupController controller = new Controllers.GroupController(CreateLogger<Controllers.GroupController>().Object,
				groupService.Object);

			groupService.Setup(s => s.GetByCode("test")).ReturnsAsync(new Group());

			// Act
			IActionResult result = await controller.GetByCode("test");

			// Assert
			result.Should().NotBeNull();

			OkObjectResult okResult = ((OkObjectResult)result);
			okResult!.StatusCode.Should().Be(200);
			okResult!.Value.Should().NotBeNull();
		}

        [Fact]
        public async void ItReturnsStatusCode417OnError()
        {
            // Arrange
            Mock<IGroupService> groupService = new();
            Controllers.GroupController controller = new Controllers.GroupController(CreateLogger<Controllers.GroupController>().Object,
                groupService.Object);

			groupService.Setup(s => s.GetByCode("test")).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.GetByCode("test");

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = ((ObjectResult)result);
            objectResult!.StatusCode.Should().Be(417);
			((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Unable to get group with code 'test'.");
		}

		#endregion
	}
}
