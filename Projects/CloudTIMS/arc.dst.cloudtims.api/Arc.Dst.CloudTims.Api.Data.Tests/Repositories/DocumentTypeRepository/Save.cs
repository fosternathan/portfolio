using Arc.Dst.CloudTims.Api.Data.Entities;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.DocumentTypeRepository
{
    public class Save: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItThrowsExceptionifDocumentTypeToSaveIsNull()
        {
            // Arrange
            IDocumentTypeRepository repository = new Data.Repositories.DocumentTypeRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.DocumentTypeRepository>().Object, CreateMapper());

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            Func<Task> act = async () => await repository.Save(null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            await act.Should().ThrowAsync<ArgumentNullException>();
            DisposeDataContext();
        }

        [Fact]
        public async void ItSavesNewDocumentType()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", []);
            IDocumentTypeRepository repository = new Data.Repositories.DocumentTypeRepository(dataContext, CreateLogger<Data.Repositories.DocumentTypeRepository>().Object,
                CreateMapper());

            // Act            
            await repository.Save(new DocumentType { Active = true, Name = "Test Manual" });
            await dataContext.SaveChangesAsync();

            // Assert
            dataContext.DocumentTypes.Count().Should().Be(4);
            dataContext.DocumentTypes.OrderBy(o => o.Name).Last().Name.Should().Be("Test Manual");
            dataContext.DocumentTypes.OrderBy(o => o.Name).Last().CreatedBy.Should().Be("testUser");
            DisposeDataContext();
        }

        [Fact]
        public async void ItSavesUpdatedDocumentType()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser1", []);
            IDocumentTypeRepository repository = new Data.Repositories.DocumentTypeRepository(dataContext, CreateLogger<Data.Repositories.DocumentTypeRepository>().Object,
                CreateMapper());


            DocumentType documentType = new DocumentType()
            {
                Id = 1,
                Name = "ZName"
            };

            // Act            
            await repository.Save(documentType);
            await dataContext.SaveChangesAsync();

            // Assert
            dataContext.DocumentTypes.Count().Should().Be(3);
            dataContext.DocumentTypes.OrderBy(o => o.Name).Last().Name.Should().Be("ZName");
            dataContext.DocumentTypes.OrderBy(o => o.Name).Last().ModifiedBy.Should().Be("testUser1");
            DisposeDataContext();
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", new MockFailCommandInterceptor(
                command => command.CommandText.StartsWith(CommandConstants.INSERT),
                new Exception()
            ));
            IDocumentTypeRepository repository = new Data.Repositories.DocumentTypeRepository(dataContext, CreateLogger<Data.Repositories.DocumentTypeRepository>().Object,
                CreateMapper());

            // Act            
            await repository.Save(new DocumentType { Active = true, Name = "Test Manual" });
            Func<Task> act = async () => await dataContext.SaveChangesAsync();

            // Assert
            await act.Should().ThrowAsync<Exception>();
            DisposeDataContext();
        }

        #endregion
    }
}
