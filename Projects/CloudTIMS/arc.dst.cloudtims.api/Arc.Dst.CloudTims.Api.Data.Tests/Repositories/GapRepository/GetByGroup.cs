using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.GapRepository
{
    public class GetByGroup: GapRepositoryTestBase
    {
		#region Test Methods

		[Theory]
		[InlineData(0)]
		[InlineData(-1)]
		public async void ItThrowsExceptionIfGroupIdIsInvalid(int groupId) 
		{
            // Arrange
            IGapRepository repository = CreateRepository(CreateDbContext<CloudTimsDataContext>());

            // Act
            Func<Task> act = async () => await repository.GetByGroup<Gap>(groupId);

			// Assert
			await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
            DisposeDataContext();
        }

		[Fact]
		public async void ItReturnsEmptyListIfNoGroupsThatMatch()
		{
            // Arrange
            IGapRepository repository = CreateRepository(CreateDbContext<CloudTimsDataContext>());

            // Act
            IList<Gap> results = await repository.GetByGroup<Gap>(999);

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
            IList<Gap> results = await repository.GetByGroup<Gap>(1);

            // Assert
            results.Should().NotBeEmpty();
			results.Count.Should().Be(9);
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
            Func<Task> act = async () => await repository.GetByGroup<Gap>(1);

			// Assert
			await act.Should().ThrowAsync<Exception>();
            DisposeDataContext();
        }

        #endregion
    }
}
