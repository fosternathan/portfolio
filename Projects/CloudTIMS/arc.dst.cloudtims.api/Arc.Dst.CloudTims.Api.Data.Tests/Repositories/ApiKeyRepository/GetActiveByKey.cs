using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.ApiKeyRepository
{
    public class GetActiveByKey: TestBase
    {
        #region Test Methods

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ItThrowsExceptionIfKeyIsInvalid(string? key)
        {
            // Arrange
            IApiKeyRepository repository = new Data.Repositories.ApiKeyRepository(CreateLogger<Data.Repositories.ApiKeyRepository>().Object,
                CreateDbContext<CloudTimsDataContext>(), CreateMapper());

            // Act
            Func<Task> act = async () => await repository.GetActiveByKey<ApiKey>(key!);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>();
            DisposeDataContext();
        }

        [Fact]
        public async Task ItThrowsExceptionOnError()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>(string.Empty, new MockFailCommandInterceptor(
                command => command.CommandText.StartsWith(CommandConstants.SELECT),
                new Exception()));
            IApiKeyRepository repository = new Data.Repositories.ApiKeyRepository(CreateLogger<Data.Repositories.ApiKeyRepository>().Object,
                dataContext, CreateMapper());

            // Act
            Func<Task> act = async () => await repository.GetActiveByKey<ApiKey>("test");

            // Assert
            await act.Should().ThrowAsync<Exception>();
            DisposeDataContext();
        }

        [Fact]
        public async Task ItReturnsNullWhenNoApiKeys()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
            IApiKeyRepository repository = new Data.Repositories.ApiKeyRepository(CreateLogger<Data.Repositories.ApiKeyRepository>().Object,
                dataContext, CreateMapper());

            // Act
            ApiKey? result = await repository.GetActiveByKey<ApiKey>("test");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task ItReturnsNullIfNoApiKeyMatchesKey()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
            IApiKeyRepository repository = new Data.Repositories.ApiKeyRepository(CreateLogger<Data.Repositories.ApiKeyRepository>().Object,
                dataContext, CreateMapper());

            dataContext.ApiKeys.Add(new()
            {
                Key = "testing",
                OwnerName = "Test Owner"
            });
            dataContext.SaveChanges();

            // Act
            ApiKey? result = await repository.GetActiveByKey<ApiKey>("test");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task ItReturnsResult()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
            IApiKeyRepository repository = new Data.Repositories.ApiKeyRepository(CreateLogger<Data.Repositories.ApiKeyRepository>().Object,
                dataContext, CreateMapper());

            dataContext.ApiKeys.Add(new()
            {
                Key = "testing",
                OwnerName = "Test Owner",
                Active = true
            });
            dataContext.SaveChanges();

            // Act
            ApiKey? result = await repository.GetActiveByKey<ApiKey>("testing");

            // Assert
            result.Should().NotBeNull();
            result!.Key.Should().Be("testing");
            result!.OwnerName.Should().Be("Test Owner");
        }

        [Fact]
        public async Task ItReturnsNullIfKeyExistsButIsNotActive()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
            IApiKeyRepository repository = new Data.Repositories.ApiKeyRepository(CreateLogger<Data.Repositories.ApiKeyRepository>().Object,
                dataContext, CreateMapper());

            dataContext.ApiKeys.Add(new()
            {
                Key = "1234",
                OwnerName = "Test Owner",
                Active = false
            });
            dataContext.SaveChanges();

            // Act
            ApiKey? result = await repository.GetActiveByKey<ApiKey>("1234");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task ItReturnsNullIfKeyExistsButIsDeleted()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
            IApiKeyRepository repository = new Data.Repositories.ApiKeyRepository(CreateLogger<Data.Repositories.ApiKeyRepository>().Object,
                dataContext, CreateMapper());

            dataContext.ApiKeys.Add(new()
            {
                Key = "1234",
                OwnerName = "Test Owner",
                Active = true,
                Deleted = true
            });
            dataContext.SaveChanges();

            // Act
            ApiKey? result = await repository.GetActiveByKey<ApiKey>("1234");

            // Assert
            result.Should().BeNull();
        }

        #endregion
    }
}
