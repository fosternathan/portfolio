using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.GapRepository
{
    public class Save : GapRepositoryTestBase
    {
        #region Test Methods

        [Fact]
        public async void IThrowsExceptionIfGapToSaveIsNull()
        {
            // Arrange
            IGapRepository repository = CreateRepository(CreateDbContext<CloudTimsDataContext>());

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            Func<Task> act = async () => await repository.Save(null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            await act.Should().ThrowAsync<ArgumentNullException>();
            DisposeDataContext();
        }

        [Fact]
        public async void ItSavesInsertedGap()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", []);
            IGapRepository repository = CreateRepository(dataContext);

            Entities.Group group = dataContext.Groups.First();
            Entities.Activity activity = dataContext.Activities.First();
            Entities.Position position = dataContext.Positions.First();

            // Act
            await repository.Save(new Entities.Gap
            {
                Active = true,
                Activity = activity,
                Group = group,
                Position = position
            });
            dataContext.SaveChanges();

            // Assert
            Entities.Gap? gap = dataContext.Gaps.FirstOrDefault(f => f.GroupId.Equals(1) && f.PositionId.Equals(1) && f.ActivityId == 1);
            gap.Should().NotBeNull();
            gap!.Active.Should().BeTrue();
            gap!.GroupId.Should().Be(1);
            gap!.ActivityId.Should().Be(1);
            gap!.PositionId.Should().Be(1);
            gap!.CreatedBy.Should().Be("testUser");
            gap!.CreatedDate.Date.Should().Be(DateTime.Now.Date);
            DisposeDataContext();
        }

        [Fact]
        public async void ItSavesUpdatedGap()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser1", []);
            IGapRepository repository = CreateRepository(dataContext);

            Entities.Gap gapToSave = dataContext.Gaps.First();
            gapToSave.Active = false;

            // Act
            await repository.Save(gapToSave);
            dataContext.SaveChanges();

            // Assert
            Entities.Gap? gap = dataContext.Gaps.FirstOrDefault(f => f.GroupId.Equals(gapToSave.GroupId) &&
                f.ActivityId.Equals(gapToSave.ActivityId) && f.PositionId.Equals(gapToSave.PositionId));
            gap.Should().NotBeNull();
            gap!.Active.Should().BeFalse();
            gap!.ModifiedBy.Should().Be("testUser1");
            gap!.ModifiedDate!.Value.Date.Should().Be(DateTime.Now.Date);
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", new MockFailCommandInterceptor(
                command => command.CommandText.StartsWith(CommandConstants.INSERT),
                new Exception()
            ));
            IGapRepository repository = CreateRepository(dataContext);

            // Act
            await repository.Save(new Entities.Gap { Active = true });
            Func<Task> act = async () => await dataContext.SaveChangesAsync();

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
