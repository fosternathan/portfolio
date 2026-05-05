using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.StateController
{
    public class GetAll : TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItReturnsResultsWithStatusCodeOf200()
        {
            // Arrange
            Mock<IStateService> service = new();
            Controllers.StateController controller = new Controllers.StateController(CreateLogger<Controllers.StateController>().Object,
                service.Object);

            service.Setup(s => s.GetAll()).ReturnsAsync(new List<State> { new() });

            // Act
            IActionResult results = await controller.GetAll();

            // Assert
            if (results != null)
            {
                OkObjectResult? okResults = results as OkObjectResult;

                okResults!.StatusCode.Should().Be(200);
                ((IList<State>?)okResults!.Value).Should().NotBeEmpty();
            }
        }

        [Fact]
        public async void ItReturnsExpectationFailedOnError()
        {
            // Arrange
            Mock<IStateService> service = new();
            Controllers.StateController controller = new Controllers.StateController(CreateLogger<Controllers.StateController>().Object,
                service.Object);

            service.Setup(s => s.GetAll()).ThrowsAsync(new Exception());

            // Act
            IActionResult results = await controller.GetAll();

            // Assert
            if (results != null)
            {
                ObjectResult? problemHttpResult = results as ObjectResult;

                problemHttpResult!.StatusCode.Should().Be(417);
                ((ProblemDetails)problemHttpResult!.Value!).Detail.Should().Be("Unable to retrieve states.");
            }
        }

        #endregion
    }
}
