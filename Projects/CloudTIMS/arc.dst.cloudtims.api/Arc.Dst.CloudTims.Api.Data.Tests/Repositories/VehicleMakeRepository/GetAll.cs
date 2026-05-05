using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.VehicleMakeRepository
{
    public class GetAll: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItReturnsEmptyCollectionIfNotVehicleMakes()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
            IVehicleMakeRepository repository = new Data.Repositories.VehicleMakeRepository(dataContext, 
                CreateLogger<Data.Repositories.VehicleMakeRepository>().Object, CreateMapper());

            dataContext.VehicleMakes.RemoveRange(dataContext.VehicleMakes);
            dataContext.SaveChanges();

            // Act
            IList<VehicleMake> results = await repository.GetAll<VehicleMake>();

            // Assert
            results.Should().BeEmpty();
            DisposeDataContext();
        }

        [Fact]
        public async void ItReturnsVehicleMakes()
        {
            // Arrange
            IVehicleMakeRepository repository = new Data.Repositories.VehicleMakeRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.VehicleMakeRepository>().Object, CreateMapper());

            // Act
            IList<VehicleMake> results = await repository.GetAll<VehicleMake>();

            // Assert
            results.Should().NotBeEmpty();
            results.Count.Should().Be(30);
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
            IVehicleMakeRepository repository = new Data.Repositories.VehicleMakeRepository(dataContext,
                CreateLogger<Data.Repositories.VehicleMakeRepository>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await repository.GetAll<VehicleMake>();

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
