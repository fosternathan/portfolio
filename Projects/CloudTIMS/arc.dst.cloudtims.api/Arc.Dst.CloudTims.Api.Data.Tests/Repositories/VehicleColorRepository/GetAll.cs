using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.VehicleColorRepository
{
    public class GetAll: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItReturnsEmptyCollectionIfNoResults()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
            IVehicleColorRepository repository = new Data.Repositories.VehicleColorRepository(dataContext,
                CreateLogger<Data.Repositories.VehicleColorRepository>().Object, CreateMapper());

            dataContext.VehicleColors.RemoveRange(dataContext.VehicleColors);
            dataContext.SaveChanges();

            // Act
            IList<VehicleColor> results = await repository.GetAll<VehicleColor>();

            // Assert
            results.Should().BeEmpty();
        }

        [Fact]
        public async void ItReturnsVehicleColors()
        {
            // Arrange
            IVehicleColorRepository repository = new Data.Repositories.VehicleColorRepository(CreateDbContext<CloudTimsDataContext>(), 
                CreateLogger<Data.Repositories.VehicleColorRepository>().Object, CreateMapper());

            // Act
            IList<VehicleColor> results = await repository.GetAll<VehicleColor>();

            // Assert
            results.Should().NotBeEmpty();
            results.Count.Should().Be(32);
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", new MockFailCommandInterceptor(
                command => command.CommandText.StartsWith(CommandConstants.SELECT),
                new Exception()));
            IVehicleColorRepository repository = new Data.Repositories.VehicleColorRepository(dataContext,
                CreateLogger<Data.Repositories.VehicleColorRepository>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await repository.GetAll<VehicleColor>();

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
