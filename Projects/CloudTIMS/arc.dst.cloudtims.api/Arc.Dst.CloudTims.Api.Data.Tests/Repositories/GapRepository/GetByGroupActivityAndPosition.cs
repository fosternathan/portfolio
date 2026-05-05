using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.GapRepository
{
    public class GetByGroupActivityAndPosition : GapRepositoryTestBase
    {
        #region Test Methods

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        public async void ItThrowsExceptionIfGroupIdIsInvalid(int groupId)
        {
            // Arrange
            IGapRepository repository = CreateRepository(CreateDbContext<CloudTimsDataContext>());

            // Act
            Func<Task> act = async () => await repository.GetByGroupActivityAndPosition<Gap>(groupId, null, 0);

            // Assert
            await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
            DisposeDataContext();
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        public async void ItThrowsExceptionIfActivityidIsInvalid(int? activityId)
        {
            // Arrange
            IGapRepository repository = CreateRepository(CreateDbContext<CloudTimsDataContext>());

            // Act
            Func<Task> act = async () => await repository.GetByGroupActivityAndPosition<Gap>(1, activityId, 0);

            // Assert
            await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
            DisposeDataContext();
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        public async void ItThrowsExceptionIfPositionIdIsInvalid(int positionId)
        {
            // Arrange
            IGapRepository repository = CreateRepository(CreateDbContext<CloudTimsDataContext>());

            // Act
            Func<Task> act = async () => await repository.GetByGroupActivityAndPosition<Gap>(1, null, positionId);

            // Assert
            await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
            DisposeDataContext();
        }

        [Fact]
        public async void ItReturnsNullIfGapIsNotFound()
        {
            // Arrange
            IGapRepository repository = CreateRepository(CreateDbContext<CloudTimsDataContext>());

            // Act
            Gap? result = await repository.GetByGroupActivityAndPosition<Gap>(999, 999, 999);

            // Assert
            result.Should().BeNull();
            DisposeDataContext();
        }

        [Fact]
        public async void ItReturnsGap()
        {
            // Arrange
            IGapRepository repository = CreateRepository(CreateDbContext<CloudTimsDataContext>());

            // Act
            Gap? result = await repository.GetByGroupActivityAndPosition<Gap>(1, null, 1);

            // Assert
            result.Should().NotBeNull();
            result!.Deleted.Should().BeFalse();
            result!.Active.Should().BeTrue();
            result!.PositionId.Should().Be(1);
            result!.ActivityId.Should().BeNull();
            result!.GroupId.Should().Be(1);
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
            Func<Task> act = async () => await repository.GetByGroupActivityAndPosition<Gap>(1, 1, 1);

            // Assert
            await act.Should().ThrowAsync<Exception>();
            DisposeDataContext();
        }
        
        #endregion
    }
}
