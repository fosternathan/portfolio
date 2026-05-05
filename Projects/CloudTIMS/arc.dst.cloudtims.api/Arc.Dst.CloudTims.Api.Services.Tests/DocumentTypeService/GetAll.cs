using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.DocumentTypeService
{
    public class GetAll: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItReturnsEmptyCollectionIfNoResults()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IDocumentTypeRepository> repository) fakes = CreateRepository<IDocumentTypeRepository>();
            IDocumentTypeService service = new Services.DocumentTypeService(CreateLogger<Services.DocumentTypeService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetAll<DocumentType>()).ReturnsAsync([]);

            // Act
            IList<DocumentType> results = await service.GetAll();

            // Assert
            results.Should().BeEmpty();
        }

        [Fact]
        public async void ItReturnsDocumentTypes()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IDocumentTypeRepository> repository) fakes = CreateRepository<IDocumentTypeRepository>();
            IDocumentTypeService service = new Services.DocumentTypeService(CreateLogger<Services.DocumentTypeService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetAll<DocumentType>()).ReturnsAsync(new List<DocumentType> { new() });

            // Act
            IList<DocumentType> results = await service.GetAll();

            // Assert
            results.Should().NotBeEmpty();
            results.Count.Should().Be(1);
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IDocumentTypeRepository> repository) fakes = CreateRepository<IDocumentTypeRepository>();
            IDocumentTypeService service = new Services.DocumentTypeService(CreateLogger<Services.DocumentTypeService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetAll<DocumentType>()).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = service.GetAll;

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
