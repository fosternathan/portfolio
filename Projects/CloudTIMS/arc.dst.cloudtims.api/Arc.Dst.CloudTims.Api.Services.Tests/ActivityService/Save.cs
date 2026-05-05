using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Exceptions;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.ActivityService
{
    public class Save: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItThrowsExceptionIfActivityToSaveIsNull() 
		{
			// Arrange
			IActivityService service = new Services.ActivityService(CreateLogger<Services.ActivityService>().Object,
				new Mock<ICloudTimsUnitOfWork>().Object, new Mock<ISecurityService>().Object, CreateMapper());

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            Func<Task> act = async () => await service.Save(null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        [Fact]
        public async void ItThrowsExceptionIfCodeAndNameAlreadyExist()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IActivityRepository> repository) fakes = CreateRepository<IActivityRepository>();
            IActivityService service = new Services.ActivityService(CreateLogger<Services.ActivityService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByCodeAndName<Activity>("TS", "Test")).ReturnsAsync(new Activity());

            // Act
            Func<Task> act = async () => await service.Save(new Activity
            {
                Code = "TS",
                Name = "Test",
                Active = true
            });

            // Assert
            await act.Should().ThrowAsync<ExistsAlreadyException>();
        }

        [Fact]
        public async void ItSavesActivity()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IActivityRepository> repository) fakes = CreateRepository<IActivityRepository>();
            IActivityService service = new Services.ActivityService(CreateLogger<Services.ActivityService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByCodeAndName<Activity>("TS", "Test")).ReturnsAsync((Activity?)null);

            // Act
            await service.Save(new Activity
            {
                Code = "TS",
                Name = "Test",
                Active = true
            });

            // Assert
            fakes.repository.Verify(v => v.Save(It.IsAny<Data.Entities.Activity>()), Times.Once);
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IActivityRepository> repository) fakes = CreateRepository<IActivityRepository>();
            IActivityService service = new Services.ActivityService(CreateLogger<Services.ActivityService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByCodeAndName<Activity>("TS", "Test")).ReturnsAsync((Activity?)null);
            fakes.repository.Setup(s => s.Save(It.IsAny<Data.Entities.Activity>())).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.Save(new Activity());

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
