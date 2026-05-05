using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.DocumentTypeRepository
{
    public class GetByName: TestBase 
    {
        #region Test Methods

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async void ItThrowsExceptionIfNameIsInvalid(string? name)
        {
            // Arrange
            IDocumentTypeRepository repository = new Data.Repositories.DocumentTypeRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.DocumentTypeRepository>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await repository.GetByName<DocumentType>(name!);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>();
        }

        [Fact]
        public async void ItReturnsNullIfNoResults()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
            IDocumentTypeRepository repository = new Data.Repositories.DocumentTypeRepository(dataContext,
                CreateLogger<Data.Repositories.DocumentTypeRepository>().Object, CreateMapper());

            // Act
            DocumentType? result = await repository.GetByName<DocumentType>("Test");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async void ItReturnsDocumentType()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
            IDocumentTypeRepository repository = new Data.Repositories.DocumentTypeRepository(dataContext,
                CreateLogger<Data.Repositories.DocumentTypeRepository>().Object, CreateMapper());

            // Act
            DocumentType? result = await repository.GetByName<DocumentType>("Manual");

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>(null, new MockFailCommandInterceptor(
                command => command.CommandText.StartsWith(CommandConstants.SELECT),
                new Exception()
            ));
            IDocumentTypeRepository repository = new Data.Repositories.DocumentTypeRepository(dataContext,
                CreateLogger<Data.Repositories.DocumentTypeRepository>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await repository.GetByName<DocumentType>("Test");

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
