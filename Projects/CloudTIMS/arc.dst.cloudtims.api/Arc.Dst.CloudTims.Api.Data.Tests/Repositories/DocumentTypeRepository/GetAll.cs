using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.DocumentTypeRepository
{
    public class GetAll: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItReturnsEmptyCollectionIfNoDocumentTypes()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
            IDocumentTypeRepository repository = new Data.Repositories.DocumentTypeRepository(dataContext, 
                CreateLogger<Data.Repositories.DocumentTypeRepository>().Object, CreateMapper());

            dataContext.DocumentTypes.RemoveRange(dataContext.DocumentTypes);
            dataContext.SaveChanges();

            // Act
            IList<DocumentType> results = await repository.GetAll<DocumentType>();

            // Assert
            results.Should().BeEmpty();
            DisposeDataContext();
        }

        [Fact]
        public async void ItReturnsDocumentTypes()
        {
            // Arrange
            IDocumentTypeRepository repository = new Data.Repositories.DocumentTypeRepository(CreateDbContext<CloudTimsDataContext>(), 
                CreateLogger<Data.Repositories.DocumentTypeRepository>().Object, CreateMapper());

            // Act
            IList<DocumentType> results = await repository.GetAll<DocumentType>();

            // Assert
            results.Should().NotBeEmpty();
            results.Count.Should().Be(3);
            DisposeDataContext();
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {

            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", new MockFailCommandInterceptor(
                command => command.CommandText.StartsWith(CommandConstants.SELECT),
                new Exception()
            ));
            IDocumentTypeRepository repository = new Data.Repositories.DocumentTypeRepository(dataContext,
                CreateLogger<Data.Repositories.DocumentTypeRepository>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await repository.GetAll<DocumentType>();

            // Assert
            await act.Should().ThrowAsync<Exception>();
            DisposeDataContext();
        }

        #endregion
    }
}
