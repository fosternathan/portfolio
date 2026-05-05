using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Exceptions;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.GroupService
{
    public class Save: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItThrowsExceptionIfGroupToSaveIsNull() 
		{
			// Arrange
			IGroupService service = new Services.GroupService(CreateLogger<Services.GroupService>().Object,
				new Mock<ICloudTimsUnitOfWork>().Object, new Mock<ISecurityService>().Object, CreateMapper());

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            Func<Task> act = async () => await service.Save(null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            await act.Should().ThrowAsync<ArgumentNullException>();
        }

        [Fact]
        public async void ItThrowsExceptionIfGroupCodeAlreadyExists()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGroupRepository> repository) fakes = CreateRepository<IGroupRepository>();
            IGroupService service = new Services.GroupService(CreateLogger<Services.GroupService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByCode<Group>("TS")).ReturnsAsync(new Group());

            // Act
            Func<Task> act = async () => await service.Save(new Group
            {
                Code = "TS",
                Name = "Test"
            });

            // Assert
            var exception = await act.Should().ThrowAsync<ExistsAlreadyException>();
            exception.Which.Message.Should().Be("Group already has a Code with value(s) 'TS'.");
        }

        [Fact]
        public async void ItSavesGroup()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGroupRepository> repository) fakes = CreateRepository<IGroupRepository>();
            IGroupService service = new Services.GroupService(CreateLogger<Services.GroupService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByCode<Group>("TS")).ReturnsAsync((Group?)null);

            // Act
            await service.Save(new Group { Active = true, Code = "TS", Name = "Test" });

            // Assert
            fakes.repository.Verify(v => v.Save(It.IsAny<Data.Entities.Group>()), Times.Once);
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGroupRepository> repository) fakes = CreateRepository<IGroupRepository>();
            IGroupService service = new Services.GroupService(CreateLogger<Services.GroupService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByCode<Group>("TS")).ReturnsAsync((Group?)null);
            fakes.repository.Setup(s => s.Save(It.IsAny<Data.Entities.Group>())).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.Save(new Group
            {
                Code = "TS",
                Name = "Test"
            });

            // Assert
            var exception = await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
