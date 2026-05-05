using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Arc.Dst.CloudTims.Api.Tests.DocumentTypeController
{
    public class Save: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItReturnsStatusCode422IfDocumentToSaveIsNull()
        {
            // Arrange
            Controllers.DocumentTypeController controller = new Controllers.DocumentTypeController(CreateLogger<Controllers.DocumentTypeController>().Object,
                new Mock<IDocumentTypeService>().Object);

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            IActionResult result = await controller.Save(null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            if(result != null)
            {
                ObjectResult objectResult = (ObjectResult)result;

                objectResult.StatusCode.Should().Be(422);
            }
        }

        [Fact]
        public async void ItReturnsStatusCode200WhenSavedSuccessfully()
        {
            // Arrange
            Controllers.DocumentTypeController controller = new Controllers.DocumentTypeController(CreateLogger<Controllers.DocumentTypeController>().Object,
                new Mock<IDocumentTypeService>().Object);

            // Act
            IActionResult result = await controller.Save(new DocumentType());

            // Assert
            if(result != null)
            {
                OkResult okResult = (OkResult)result;

                okResult.StatusCode.Should().Be(200);
            }
        }

        [Fact]
        public async void ItReturnsStatusCode417WhenSaveFails()
        {
            // Arrange
            Mock<IDocumentTypeService> documentTypeService = new();
            Controllers.DocumentTypeController controller = new Controllers.DocumentTypeController(CreateLogger<Controllers.DocumentTypeController>().Object,
                documentTypeService.Object);

            documentTypeService.Setup(s => s.Save(It.IsAny<DocumentType>())).ThrowsAsync(new Exception());

            // Act
            IActionResult result = await controller.Save(new DocumentType());

            // Assert
            if (result != null)
            {
                ObjectResult? problemHttpResult = result as ObjectResult;

                problemHttpResult!.StatusCode.Should().Be(417);
                ((ProblemDetails)problemHttpResult!.Value!).Detail.Should().Be("Unable to save document type.");
            }
        }

        #endregion
    }
}
