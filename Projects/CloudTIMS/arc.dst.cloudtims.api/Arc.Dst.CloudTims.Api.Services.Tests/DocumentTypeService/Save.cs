using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.DocumentTypeService
{
    public class Save: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItThrowsExceptionIfDocumentTypeToSaveIsNull()
        {
            // Arrange
            IDocumentTypeService service = new Services.DocumentTypeService(CreateLogger<Services.DocumentTypeService>().Object,
                new Mock<ICloudTimsUnitOfWork>().Object, new Mock<ISecurityService>().Object, CreateMapper());

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            Func<Task> act = async () => await service.Save(null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            await act.Should().ThrowAsync<ArgumentNullException>();
        }

        [Fact]
        public async void ItCallsSaveOnRepository()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IDocumentTypeRepository> repository) fakes = CreateRepository<IDocumentTypeRepository>();
            IDocumentTypeService service = new Services.DocumentTypeService(CreateLogger<Services.DocumentTypeService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            // Act
            await service.Save(new Models.DocumentType { Active = true, Name = "Test" });

            // Assert
            fakes.repository.Verify(v => v.Save(It.Is<Data.Entities.DocumentType>(s => s.Id.Equals(0))), Times.Once);
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IDocumentTypeRepository> repository) fakes = CreateRepository<IDocumentTypeRepository>();
            IDocumentTypeService service = new Services.DocumentTypeService(CreateLogger<Services.DocumentTypeService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.Save(It.IsAny<Data.Entities.DocumentType>())).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.Save(new Models.DocumentType { Active = true, Name = "Test" });

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
