using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.GapRepository
{
    public class GetAll: GapRepositoryTestBase
    {
		#region Test Methods

		[Fact]
		public async void ItReturnsEmptyCollectionIfNoGaps() 
		{
			// Arrange
			CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
			IGapRepository repository = CreateRepository(dataContext);

			dataContext.RemoveRange(dataContext.Gaps);
			dataContext.SaveChanges();

			// Act
			IList<Gap> results = await repository.GetAll<Gap>();

			// Assert
			results.Should().BeEmpty();
            DisposeDataContext();
        }

		[Fact]
		public async void ItReturnsGaps()
		{
            // Arrange
            IGapRepository repository = CreateRepository(CreateDbContext<CloudTimsDataContext>());

			// Act
			IList<Gap> results = await repository.GetAll<Gap>();

			// Assert
			results.Should().NotBeEmpty();
			results.Count.Should().Be(129);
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
            IGapRepository repository = CreateRepository(dataContext);

            // Act
            Func<Task> act = async () => await repository.GetAll<Gap>();

			// Assert
			await act.Should().ThrowAsync<Exception>();
            DisposeDataContext();
        }
        
        #endregion
    }
}
