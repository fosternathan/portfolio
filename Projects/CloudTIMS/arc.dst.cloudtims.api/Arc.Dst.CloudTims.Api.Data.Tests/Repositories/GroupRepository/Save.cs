using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.GroupRepository
{
    public class Save: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItThrowsExceptionIfGroupToSaveIsNull()
        {
            // Arrange
            IGroupRepository repository = new Data.Repositories.GroupRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.GroupRepository>().Object, CreateMapper());

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            Func<Task> act = async () => await repository.Save(null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            await act.Should().ThrowAsync<ArgumentNullException>();
        }

        [Fact]
        public async void ItSavesInsertedGroup()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", []);
            IGroupRepository repository = new Data.Repositories.GroupRepository(dataContext,
                CreateLogger<Data.Repositories.GroupRepository>().Object, CreateMapper());

            // Act
            await repository.Save(new()
            {
                Active = true,
                Code = "TST",
                Name = "Test"
            });
            dataContext.SaveChanges();

            // Assert
            Entities.Group? group = dataContext.Groups.FirstOrDefault(f => f.Name.Equals("Test"));
            group.Should().NotBeNull();
            group!.Code.Should().Be("TST");
            group!.Name.Should().Be("Test");
            group!.Active.Should().BeTrue();
            group!.CreatedBy.Should().Be("testUser");
            group!.CreatedDate.Date.Should().Be(DateTime.Now.Date);
            DisposeDataContext();
        }

        [Fact]
        public async void ItSavesUpdatedGroup()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser1", []);
            IGroupRepository repository = new Data.Repositories.GroupRepository(dataContext,
                CreateLogger<Data.Repositories.GroupRepository>().Object, CreateMapper());

            Entities.Group groupToSave = dataContext.Groups.First();
            groupToSave.Name = "Test Update";
            groupToSave.Active = false;

            // Act
            await repository.Save(groupToSave);
            dataContext.SaveChanges();

            // Assert
            Entities.Group? group = dataContext.Groups.FirstOrDefault(f => f.Name.Equals("Test Update"));
            group.Should().NotBeNull();
            group!.Name.Should().Be("Test Update");
            group!.Active.Should().BeFalse();
            group!.ModifiedBy.Should().Be("testUser1");
            group!.ModifiedDate!.Value.Date.Should().Be(DateTime.Now.Date);
            DisposeDataContext();
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser1", new MockFailCommandInterceptor(
                command => command.CommandText.StartsWith(CommandConstants.INSERT),
                new Exception()
            ));
            IGroupRepository repository = new Data.Repositories.GroupRepository(dataContext,
                CreateLogger<Data.Repositories.GroupRepository>().Object, CreateMapper());

            // Act
            await repository.Save(new()
            {
                Code = "1111111111111",
            });
            Func<Task> act = async () => await dataContext.SaveChangesAsync();

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
