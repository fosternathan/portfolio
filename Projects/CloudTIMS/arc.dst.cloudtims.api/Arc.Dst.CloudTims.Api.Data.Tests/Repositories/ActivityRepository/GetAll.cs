using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.ActivityRepository
{
    public class GetAll: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItReturnsEmptyCollectionIfNoActivities() 
		{
			// Arrange
			CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
			IActivityRepository repository = new Data.Repositories.ActivityRepository(dataContext,
				CreateLogger<Data.Repositories.ActivityRepository>().Object, CreateMapper());

			dataContext.Gaps.RemoveRange(dataContext.Gaps);
			dataContext.Activities.RemoveRange(dataContext.Activities);
			dataContext.SaveChanges();

            // Act
            IList<Activity> results = await repository.GetAll<Activity>();

			// Assert
			results.Should().BeEmpty();
			DisposeDataContext();
		}

		[Fact]
		public async void ItReturnsActivities()
		{
            // Arrange
            IActivityRepository repository = new Data.Repositories.ActivityRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.ActivityRepository>().Object, CreateMapper());

            // Act
            IList<Activity> results = await repository.GetAll<Activity>();

			// Assert
			results.Should().NotBeEmpty();
			results.Count.Should().Be(35);
			DisposeDataContext();
        }

		[Fact]
		public async void ItThrowsExceptionOnError()
        {
			// Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", new MockFailCommandInterceptor(
				command => command.CommandText.StartsWith(CommandConstants.SELECT),
				new Exception()
			));
            IActivityRepository repository = new Data.Repositories.ActivityRepository(dataContext,
                CreateLogger<Data.Repositories.ActivityRepository>().Object, CreateMapper());

			// Act
			Func<Task> act = async () => await repository.GetAll<Activity>();

			// Assert
			await act.Should().ThrowAsync<Exception>();
			DisposeDataContext();
        }

        #endregion
    }
}
