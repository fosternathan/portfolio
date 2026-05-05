using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.StateService
{
    public class Save: TestBase
    {
        #region Test Methods

        [Fact]
        public async Task ItThrowsExceptionIfStateIsNull()
        {
            // Arrange
            IStateService service = new Services.StateService(CreateLogger<Services.StateService>().Object,
                new Mock<ICloudTimsUnitOfWork>().Object, new Mock<ISecurityService>().Object, CreateMapper());

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            Func<Task> act = async () => await service.Save(null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            await act.Should().ThrowAsync<ArgumentNullException>();
        }

        [Fact]
        public async Task ItSavesANewState()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IStateRepository> repository) fakes = CreateRepository<IStateRepository>();
            Mock<ISecurityService> securityService = new();
            IStateService service = new Services.StateService(CreateLogger<Services.StateService>().Object,
                fakes.unitOfWork.Object, securityService.Object, CreateMapper());

            securityService.Setup(p => p.LoggedInUser).Returns(new Authentication.Models.User() { EmailAddress = "test@test.com" });

            // Act
            await service.Save(new Models.State
            {
                Abbreviation = "TS",
                Name = "Test",
                Active = true
            });

            // Assert
            fakes.repository.Verify(v => v.Save(It.IsAny<Data.Entities.State>(), "test"), Times.Once());
        }

        [Fact]
        public async Task ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IStateRepository> repository) fakes = CreateRepository<IStateRepository>();
            Mock<ISecurityService> securityService = new();
            IStateService service = new Services.StateService(CreateLogger<Services.StateService>().Object,
                fakes.unitOfWork.Object, securityService.Object, CreateMapper());

            securityService.Setup(p => p.LoggedInUser).Returns(new Authentication.Models.User() { EmailAddress = "test@test.com" });
            fakes.repository.Setup(s => s.Save(It.IsAny<Data.Entities.State>(), "test")).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.Save(new Models.State
            {
                Abbreviation = "TS",
                Name = "Test",
                Active = true
            });

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
