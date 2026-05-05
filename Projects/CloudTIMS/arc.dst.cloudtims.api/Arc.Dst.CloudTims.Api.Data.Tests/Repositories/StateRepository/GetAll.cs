using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.StateRepository
{
    public class GetAll: TestBase
    {
        #region Test Methods

        [Fact]
        public async Task ItThrowsExceptionOnError()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>(string.Empty, new MockFailCommandInterceptor(
                command => command.CommandText.StartsWith(CommandConstants.SELECT),
                new Exception()));
            IStateRepository repository = new Data.Repositories.StateRepository(CreateLogger<Data.Repositories.StateRepository>().Object, dataContext,
                CreateMapper());

            // Act
            Func<Task> act = async () => await repository.GetAll<State>();

            // Assert
            await act.Should().ThrowAsync<Exception>();
            DisposeDataContext();
        }

        [Fact]
        public async Task ItReturnsEmptyCollectionIfNoResults()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
            IStateRepository repository = new Data.Repositories.StateRepository(CreateLogger<Data.Repositories.StateRepository>().Object, dataContext,
                CreateMapper());

            dataContext.States.RemoveRange(dataContext.States);
            dataContext.SaveChanges();

            // Act
            IList<State> results = await repository.GetAll<State>();

            // Assert
            results.Should().BeEmpty();
            DisposeDataContext();
        }

        [Fact]
        public async Task ItReturnsResults()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
            IStateRepository repository = new Data.Repositories.StateRepository(CreateLogger<Data.Repositories.StateRepository>().Object, dataContext,
                CreateMapper());

            // Act
            IList<State> results = await repository.GetAll<State>();

            // Assert
            results.Should().NotBeEmpty();
        }

        #endregion
    }
}
