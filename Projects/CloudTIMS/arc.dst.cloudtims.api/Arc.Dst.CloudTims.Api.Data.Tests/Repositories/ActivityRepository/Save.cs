using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.ActivityRepository
{
    public class Save: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItThrowsExceptionIfActivityToSaveIsNull() 
		{
			// Arrange
			IActivityRepository repository = new Data.Repositories.ActivityRepository(CreateDbContext<CloudTimsDataContext>(),
				CreateLogger<Data.Repositories.ActivityRepository>().Object, CreateMapper());

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            Func<Task> act = async () => await repository.Save(null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            await act.Should().ThrowAsync<ArgumentNullException>();
            DisposeDataContext();
        }

        [Fact]
        public async void ItSavesInsertedActivity()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", []);
            IActivityRepository repository = new Data.Repositories.ActivityRepository(dataContext,
                CreateLogger<Data.Repositories.ActivityRepository>().Object, CreateMapper());

            // Act
            await repository.Save(new()
            {
                Active = true,
                Code = "TS",
                Name = "Test"
            });
            dataContext.SaveChanges();

            // Assert
            Entities.Activity? activity = dataContext.Activities.FirstOrDefault(f => f.Name.Equals("Test"));
            activity.Should().NotBeNull();
            activity!.Active.Should().BeTrue();
            activity!.Code.Should().Be("TS");
            activity!.Name.Should().Be("Test");
            activity!.CreatedBy.Should().Be("testUser");
            activity!.CreatedDate.Date.Should().Be(DateTime.Now.Date);
            DisposeDataContext();
        }

        [Fact]
        public async void ItSaveUpdatedActivity()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser1", []);
            IActivityRepository repository = new Data.Repositories.ActivityRepository(dataContext,
                CreateLogger<Data.Repositories.ActivityRepository>().Object, CreateMapper());

            Entities.Activity activityToSave = dataContext.Activities.First();
            activityToSave.Active = false;
            activityToSave.Name = "Test Update";
            dataContext.SaveChanges();

            // Act
            await repository.Save(activityToSave);

            // Assert
            Entities.Activity? activity = dataContext.Activities.FirstOrDefault(f => f.Name.Equals("Test Update"));
            activity.Should().NotBeNull();
            activity!.Name.Should().Be("Test Update");
            activity!.ModifiedBy.Should().Be("testUser1");
            activity!.ModifiedDate!.Value.Date.Should().Be(DateTime.Now.Date);
            DisposeDataContext();
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", new MockFailCommandInterceptor(
                command => command.CommandText.StartsWith(CommandConstants.INSERT),
                new Exception()
            ));
            IActivityRepository repository = new Data.Repositories.ActivityRepository(dataContext,
                CreateLogger<Data.Repositories.ActivityRepository>().Object, CreateMapper());

            // Act
            await repository.Save(new()
            {
                Active = true,
                Code = "TS",
                Name = "Test"
            });
            Func<Task> act = async () => await dataContext.SaveChangesAsync();

            // Assert
            await act.Should().ThrowAsync<Exception>();
            DisposeDataContext();
        }

        #endregion
    }
}
