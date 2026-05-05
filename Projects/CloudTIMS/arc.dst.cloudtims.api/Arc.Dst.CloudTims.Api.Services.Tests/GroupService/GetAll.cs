using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.GroupService
{
    public class GetAll: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItReturnsEmptyCollectionIfNoGroups()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGroupRepository> repository) fakes = CreateRepository<IGroupRepository>();
            IGroupService service = new Services.GroupService(CreateLogger<Services.GroupService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetAll<Group>()).ReturnsAsync([]);

            // Act
            IList<Group> results = await service.GetAll();

            // Assert
            results.Should().BeEmpty();
        }

        [Fact]
        public async void ItReturnsGroups() 
		{
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGroupRepository> repository) fakes = CreateRepository<IGroupRepository>();
            IGroupService service = new Services.GroupService(CreateLogger<Services.GroupService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetAll<Group>()).ReturnsAsync(new List<Group>
            { 
                new(),
                new()
            });

            // Act
            IList<Group> results = await service.GetAll();

            // Assert
            results.Should().NotBeEmpty();
            results.Count.Should().Be(2);
		}

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGroupRepository> repository) fakes = CreateRepository<IGroupRepository>();
            IGroupService service = new Services.GroupService(CreateLogger<Services.GroupService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetAll<Group>()).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.GetAll();

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
