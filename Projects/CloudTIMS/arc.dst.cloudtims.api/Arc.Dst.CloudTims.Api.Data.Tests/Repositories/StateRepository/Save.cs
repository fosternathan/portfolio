using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.StateRepository
{
    public class Save: TestBase
    {
        #region Test Methods

        [Fact]
        public async Task ItThrowsExceptionIfStateIsNull()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
            IStateRepository repository = new Data.Repositories.StateRepository(CreateLogger<Data.Repositories.StateRepository>().Object, dataContext,
                CreateMapper());

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            Func<Task> act = async () => await repository.Save(null, null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            await act.Should().ThrowAsync<ArgumentNullException>();
            DisposeDataContext();
        }

        [Fact]
        public async Task ItThrowsExceptionOnErrorWhenInserting()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>(string.Empty, new MockFailCommandInterceptor(command =>
                command.CommandText.StartsWith(CommandConstants.INSERT),
                new Exception()));
            IStateRepository repository = new Data.Repositories.StateRepository(CreateLogger<Data.Repositories.StateRepository>().Object, dataContext,
                CreateMapper());

            // Act
            await repository.Save(new Entities.State() { Active = true, Abbreviation = "TS", Name = "Test"}, "test");
            Func<Task> act = async () => await dataContext.SaveChangesAsync();          

            // Assert
            await act.Should().ThrowAsync<Exception>();
            DisposeDataContext();
        }

        [Fact]
        public async Task ItThrowsExceptionOnErrorWhenUpdating()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>(string.Empty, new MockFailCommandInterceptor(command =>
                command.CommandText.StartsWith(CommandConstants.UPDATE),
                new Exception()));
            IStateRepository repository = new Data.Repositories.StateRepository(CreateLogger<Data.Repositories.StateRepository>().Object, dataContext,
                CreateMapper());

            Entities.State state = dataContext.States.First();
            state.Abbreviation = "TS";

            // Act
            await repository.Save(state, "test");
            Func<Task> act = async () => await dataContext.SaveChangesAsync();

            // Assert
            await act.Should().ThrowAsync<Exception>();
            DisposeDataContext();
        }

        [Fact]
        public async Task ItDoesNotThrowExceptionOnSuccess()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
            IStateRepository repository = new Data.Repositories.StateRepository(CreateLogger<Data.Repositories.StateRepository>().Object, dataContext,
                CreateMapper());

            // Act
            await repository.Save(new Entities.State() { Active = true, Abbreviation = "TS", Name = "Test" }, "test");
            Func<Task> act = async () => await dataContext.SaveChangesAsync();

            // Assert
            await act.Should().NotThrowAsync<Exception>();
            dataContext.States.First(f => f.Abbreviation.Equals("TS")).Should().NotBeNull();
            DisposeDataContext();
        }

        #endregion
    }
}
