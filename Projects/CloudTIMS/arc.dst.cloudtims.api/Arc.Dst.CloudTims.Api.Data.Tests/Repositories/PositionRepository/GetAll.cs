using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.PositionRepository
{
    public class GetAll : TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItReturnsEmptyCollectionIfNotPositions()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
            IPositionRepository repository = new Data.Repositories.PositionRepository(dataContext,
                CreateLogger<Data.Repositories.PositionRepository>().Object, CreateMapper());

            dataContext.Positions.RemoveRange(dataContext.Positions);
            dataContext.SaveChanges();

            // Act
            IList<Position> results = await repository.GetAll<Position>();

            // Assert
            results.Should().BeEmpty();
            DisposeDataContext();
        }

        [Fact]
        public async void ItReturnsPositions() 
		{ 
			// Arrange
			IPositionRepository repository = new Data.Repositories.PositionRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.PositionRepository>().Object, CreateMapper());

            // Act
            IList<Position> results = await repository.GetAll<Position>();

            // Assert
            results.Should().NotBeEmpty();
            results.Count().Should().Be(11);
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
            IPositionRepository repository = new Data.Repositories.PositionRepository(dataContext,
                CreateLogger<Data.Repositories.PositionRepository>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await repository.GetAll<Position>();

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }
        

        #endregion
    }
}
