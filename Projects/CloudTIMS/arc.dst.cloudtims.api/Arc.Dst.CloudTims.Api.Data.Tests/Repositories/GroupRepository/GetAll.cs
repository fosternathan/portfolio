using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.GroupRepository
{
    public class GetAll: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItReturnsEmptyCollectionIfNoGroups() 
		{
			// Arrange
			CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
			IGroupRepository repository = new Data.Repositories.GroupRepository(dataContext, 
				CreateLogger<Data.Repositories.GroupRepository>().Object, CreateMapper());

			dataContext.Groups.RemoveRange(dataContext.Groups);
			dataContext.SaveChanges();

			// Act
			IList<Group> results = await repository.GetAll<Group>();

			// Assert
			results.Should().BeEmpty();
			DisposeDataContext();
		}

		[Fact]
		public async void ItReturnsGroups()
		{
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
            IGroupRepository repository = new Data.Repositories.GroupRepository(dataContext,
                CreateLogger<Data.Repositories.GroupRepository>().Object, CreateMapper());

            // Act
            IList<Group> results = await repository.GetAll<Group>();

            // Assert
            results.Should().NotBeEmpty();
			results.Count.Should().Be(11);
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
            IGroupRepository repository = new Data.Repositories.GroupRepository(dataContext,
                CreateLogger<Data.Repositories.GroupRepository>().Object, CreateMapper());

			// Act
			Func<Task> act = repository.GetAll<Group>;

			// Assert
			await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
