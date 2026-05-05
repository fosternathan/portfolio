using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.VehicleMakeRepository
{
    public class Save: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItThrowsExceptionIfVehicleMakeToSaveIsNull() 
		{
			// Arrange
			IVehicleMakeRepository repository = new Data.Repositories.VehicleMakeRepository(CreateDbContext<CloudTimsDataContext>(),
				CreateLogger<Data.Repositories.VehicleMakeRepository>().Object, CreateMapper());

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            Func<Task> act = async () => await repository.Save(null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            await act.Should().ThrowAsync<ArgumentNullException>();			
		}

		[Fact]
		public async void ItSavesInsertedVehicleMake() 
		{
			// Arrange
			CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", []);
            IVehicleMakeRepository repository = new Data.Repositories.VehicleMakeRepository(dataContext,
                CreateLogger<Data.Repositories.VehicleMakeRepository>().Object, CreateMapper());

			// Act
			await repository.Save(new Entities.VehicleMake
			{
				Name = "Test Make",
				Active = true
			});
			dataContext.SaveChanges();

			// Assert
			Entities.VehicleMake? inserted = dataContext.VehicleMakes.FirstOrDefault(f => f.Name.Equals("Test Make"));
			inserted.Should().NotBeNull();
			inserted!.CreatedBy.Should().Be("testUser");
			inserted!.CreatedDate.Date.Should().Be(DateTime.Now.Date);
        }

		[Fact]
		public async void ItSavesUpdatedVehicleMake()
		{
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser1", []);
            IVehicleMakeRepository repository = new Data.Repositories.VehicleMakeRepository(dataContext,
                CreateLogger<Data.Repositories.VehicleMakeRepository>().Object, CreateMapper());

			Entities.VehicleMake vehicleMake = dataContext.VehicleMakes.First();
			vehicleMake.Name = "Test Make Update";
			vehicleMake.Active = false;

            // Act
            await repository.Save(vehicleMake);
            dataContext.SaveChanges();

            // Assert
            Entities.VehicleMake? inserted = dataContext.VehicleMakes.FirstOrDefault(f => f.Name.Equals("Test Make Update"));
            inserted.Should().NotBeNull();
            inserted!.ModifiedBy.Should().Be("testUser1");
            inserted!.ModifiedDate!.Value.Date.Should().Be(DateTime.Now.Date);
        }

		[Fact]
		public async void ItThrowsExceptionOnError()
		{
            // Arrrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", new MockFailCommandInterceptor(
                command => command.CommandText.StartsWith(CommandConstants.INSERT),
                new Exception()
            ));
            IVehicleMakeRepository repository = new Data.Repositories.VehicleMakeRepository(dataContext,
                CreateLogger<Data.Repositories.VehicleMakeRepository>().Object, CreateMapper());

            // Act
            await repository.Save(new Entities.VehicleMake
            {
                Name = "Test Make",
                Active = true
            });
            Func<Task> act = async () => await dataContext.SaveChangesAsync();

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
