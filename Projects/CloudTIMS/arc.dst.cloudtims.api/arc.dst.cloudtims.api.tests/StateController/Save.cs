using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.StateController
{
    public class Save : TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItReturnsStatusCode422IfStateToSaveIsNull()
        {
            // Arrange
            Controllers.StateController controller = new Controllers.StateController(CreateLogger<Controllers.StateController>().Object,
                new Mock<IStateService>().Object);

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            IActionResult result = await controller.Save(null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            if (result != null)
            {
                ObjectResult objectResult = (ObjectResult)result;

                objectResult.StatusCode.Should().Be(422);
            }
        }

        [Fact]
        public async void ItReturnsStatusCode200WhenSavedSuccessfully()
        {
            // Arrange
            Controllers.StateController controller = new Controllers.StateController(CreateLogger<Controllers.StateController>().Object,
                new Mock<IStateService>().Object);

            // Act
            IActionResult result = await controller.Save(new State());

            // Assert
            if (result != null)
            {
                OkResult okResult = (OkResult)result;

                okResult.StatusCode.Should().Be(200);
            }
        }

        [Fact]
        public async void ItReturnsStatusCode417WhenSaveFails()
        {
            // Arrange
            Mock<IStateService> documentTypeService = new();
            Controllers.StateController controller = new Controllers.StateController(CreateLogger<Controllers.StateController>().Object,
                documentTypeService.Object);

            documentTypeService.Setup(s => s.Save(It.IsAny<State>())).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.Save(new State());

            // Assert
            if (result != null)
            {
                ObjectResult? problemHttpResult = result as ObjectResult;

                problemHttpResult!.StatusCode.Should().Be(417);
                ((ProblemDetails)problemHttpResult!.Value!).Detail.Should().Be("Unable to save state.");
            }
        }

        #endregion
    }
}
