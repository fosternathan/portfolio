using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.VehicleColorRepository
{
    public class Save: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItThrowsExceptionIfVehicleColorToSaveIsNull()
        {
            // Arrange
            IVehicleColorRepository repository = new Data.Repositories.VehicleColorRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.VehicleColorRepository>().Object, CreateMapper());

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            Func<Task> act = async () => await repository.Save(null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            await act.Should().ThrowAsync<ArgumentNullException>();
            DisposeDataContext();
        }

        [Fact]
        public async void ItSavesInsertedVehicleColor()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", []);
            IVehicleColorRepository repository = new Data.Repositories.VehicleColorRepository(dataContext, CreateLogger<Data.Repositories.VehicleColorRepository>().Object,
                CreateMapper());

            // Act
            await repository.Save(new Entities.VehicleColor() { Active = true, Code = "TS", Name = "Turtle Shell Green" });
            dataContext.SaveChanges();

            // Assert
            dataContext.VehicleColors.Count().Should().Be(33);
            DisposeDataContext();
        }

        [Fact]
        public async void ItSavesUpdatedVehicleColor()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", []);
            IVehicleColorRepository repository = new Data.Repositories.VehicleColorRepository(dataContext, CreateLogger<Data.Repositories.VehicleColorRepository>().Object,
                CreateMapper());

            Entities.VehicleColor vehicleColor = dataContext.VehicleColors.OrderBy(o => o.Name).First();
            vehicleColor.Name = "test";

            // Act
            await repository.Save(vehicleColor);
            dataContext.SaveChanges();

            // Assert
            dataContext.VehicleColors.First(f => f.Name.Equals("test")).Name.Should().Be("test");
            DisposeDataContext();
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", new MockFailCommandInterceptor(
                command => command.CommandText.StartsWith(CommandConstants.INSERT),
                new Exception()));
            IVehicleColorRepository repository = new Data.Repositories.VehicleColorRepository(dataContext, CreateLogger<Data.Repositories.VehicleColorRepository>().Object,
                CreateMapper());

            // Act
            await repository.Save(new Entities.VehicleColor() { Active = true, Code = "TS", Name = "Turtle Shell Green" });
            Func<Task<int>> act = async () => await dataContext.SaveChangesAsync();

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
