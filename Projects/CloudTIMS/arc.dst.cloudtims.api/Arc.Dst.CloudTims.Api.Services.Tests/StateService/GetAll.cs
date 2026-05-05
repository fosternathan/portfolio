using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.StateService
{
    public class GetAll: TestBase
    {
        #region Test Methods

        [Fact]
        public async Task ItReturnsNullIfNoResults()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IStateRepository> repository) fakes = CreateRepository<IStateRepository>();
            IStateService service = new Services.StateService(CreateLogger<Services.StateService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetAll<State>()).ReturnsAsync([]);

            // Act
            IList<State> results = await service.GetAll();

            // Assert
            results.Should().BeEmpty();
        }

        [Fact]
        public async Task ItReturnsStates()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IStateRepository> repository) fakes = CreateRepository<IStateRepository>();
            IStateService service = new Services.StateService(CreateLogger<Services.StateService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetAll<State>()).ReturnsAsync(new List<State>
            {
                new() { Abbreviation = "AL", Name = "Alabama", Active = true },
                new() { Abbreviation = "TS", Name = "Test", Active = false }
            });

            // Act
            IList<State> results = await service.GetAll();

            // Assert
            results.Should().NotBeNull();
            results.Count.Should().Be(2);
            results.First().Abbreviation.Should().Be("AL");
        }

        [Fact]
        public async Task ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IStateRepository> repository) fakes = CreateRepository<IStateRepository>();
            IStateService service = new Services.StateService(CreateLogger<Services.StateService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetAll<State>()).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = service.GetAll;

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
