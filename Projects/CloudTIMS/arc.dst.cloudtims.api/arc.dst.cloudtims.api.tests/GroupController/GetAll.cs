using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.GroupController
{
    public class GetAll: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItReturnsStatusCode200AndResults()
        {
            // Arrange
            Mock<IGroupService> groupService = new();
            Controllers.GroupController controller = new Controllers.GroupController(CreateLogger<Controllers.GroupController>().Object,
                groupService.Object);

            groupService.Setup(s => s.GetAll()).ReturnsAsync(new List<Group> { new() });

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
            // Arrange
            Mock<IGroupService> groupService = new();
            Controllers.GroupController controller = new Controllers.GroupController(CreateLogger<Controllers.GroupController>().Object,
                groupService.Object);

            groupService.Setup(s => s.GetAll()).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.GetAll();

            // Assert
            result.Should().NotBeNull();

            ObjectResult objectResult = (ObjectResult)result;
            objectResult!.StatusCode.Should().Be(417);
            ((ProblemDetails)objectResult!.Value!).Detail.Should().Be("Unable to get groups.");
        }

        #endregion
    }
}
