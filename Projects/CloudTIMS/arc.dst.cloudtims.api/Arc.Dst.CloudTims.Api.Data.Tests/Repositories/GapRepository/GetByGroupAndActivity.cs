using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.GapRepository
{
    public class GetByGroupAndActivity:GapRepositoryTestBase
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
            Func<Task> act = async () => await repository.GetByGroupAndActivity<Gap>(groupId, null);

            // Assert
            await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
            DisposeDataContext();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async void ItThrowsExceptionIfActivityIdIsInvalid(int? activityId)
        {
            // Arrange
            IGapRepository repository = CreateRepository(CreateDbContext<CloudTimsDataContext>());

            // Act
            Func<Task> act = async () => await repository.GetByGroupAndActivity<Gap>(1, activityId);

            // Assert
            await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
            DisposeDataContext();
        }

        [Fact]
        public async void ItReturnsEmptyCollectionIfNoResults()
        {
            // Arrange
            IGapRepository repository = CreateRepository(CreateDbContext<CloudTimsDataContext>());

            // Act
            IList<Gap> results = await repository.GetByGroupAndActivity<Gap>(999, null);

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
            IList<Gap> results = await repository.GetByGroupAndActivity<Gap>(1, null);

            // Assert
            results.Should().NotBeEmpty();
            results.Count().Should().Be(9);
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
            Func<Task> act = async () => await repository.GetByGroupAndActivity<Gap>(1, 1);

            // Assert
            await act.Should().ThrowAsync<Exception>();
            DisposeDataContext();
        }

        #endregion
    }
}
