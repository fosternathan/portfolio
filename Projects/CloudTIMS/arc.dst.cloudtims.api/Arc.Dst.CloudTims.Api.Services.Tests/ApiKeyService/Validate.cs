using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Authentication.Models;
using AspNetCore.Authentication.ApiKey;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.ApiKeyService
{
    public class Validate: TestBase
    {
        #region Test Methods

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ItThrowsExceptionIfKeyIsInvalid(string? key)
        {
            // Arrange
            IApiKeyService service = new Services.ApiKeyService(CreateLogger<Services.ApiKeyService>().Object,
                new Mock<ICloudTimsUnitOfWork>().Object, new Mock<ISecurityService>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await service.Validate(key!);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>();
        }

        [Fact]
        public async Task ItReturnsNullIfNoApiKeysExist()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IApiKeyRepository> repository) fakes = CreateRepository<IApiKeyRepository>();
            IApiKeyService service = new Services.ApiKeyService(CreateLogger<Services.ApiKeyService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetActiveByKey<ApiKey>("testKey")).ReturnsAsync((ApiKey?)null);

            // Act
            IApiKey? result = await service.Validate("test");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task ItReturnsResults()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IApiKeyRepository> repository) fakes = CreateRepository<IApiKeyRepository>();
            IApiKeyService service = new Services.ApiKeyService(CreateLogger<Services.ApiKeyService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetActiveByKey<ApiKey>("test")).ReturnsAsync(new ApiKey
            {
                Key = "test",
                OwnerName = "Test Owner"
            });

            // Act
            IApiKey? result = await service.Validate("test");

            // Assert
            result.Should().NotBeNull();
            result!.Key.Should().Be("test");
            result!.OwnerName.Should().Be("Test Owner");
        }


        #endregion
    }
}
