using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.ActivityService
{
    public class GetAll: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItReturnsEmptyCollectionIfNoActivities() 
		{
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IActivityRepository> repository) fakes = CreateRepository<IActivityRepository>();
            IActivityService service = new Services.ActivityService(CreateLogger<Services.ActivityService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

			fakes.repository.Setup(s => s.GetAll<Activity>()).ReturnsAsync(new List<Activity>());

			// Act
			IList<Activity> results = await service.GetAll();

			// Assert
			results.Should().BeEmpty();			
		}

		[Fact]
		public async void ItReturnsActivities() 
		{
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IActivityRepository> repository) fakes = CreateRepository<IActivityRepository>();
            IActivityService service = new Services.ActivityService(CreateLogger<Services.ActivityService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetAll<Activity>()).ReturnsAsync(new List<Activity>()
			{
				new(),
				new()
			});

			// Act
			IList<Activity> results = await service.GetAll();

			// Assert
			results.Should().NotBeEmpty();
			results.Count.Should().Be(2);
        }

		[Fact]
		public async void ItThrowsExceptionOnError()
		{
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IActivityRepository> repository) fakes = CreateRepository<IActivityRepository>();
            IActivityService service = new Services.ActivityService(CreateLogger<Services.ActivityService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

			fakes.repository.Setup(s => s.GetAll<Activity>()).ThrowsAsync(new Exception());

			// Act
			Func<Task> act = async () => await service.GetAll();

			// Assert
			await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
