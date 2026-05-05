using Arc.Dst.CloudTims.Api.Data.Entities;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.VehicleModelRepository
{
    public class Save: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItThrowsExceptionIfVehicleModelIsNull() 
		{
			// Arrange
			IVehicleModelRepository repository = new Data.Repositories.VehicleModelRepository(CreateDbContext<CloudTimsDataContext>(),
				CreateLogger<Data.Repositories.VehicleModelRepository>().Object, CreateMapper());

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            Func<Task> act = async () => await repository.Save(null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            await act.Should().ThrowAsync<ArgumentNullException>();
			DisposeDataContext();
		}

		[Fact]
		public async void ItSavesInsertedVehicleModel()
		{
			// Arrange
			CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", []);
            IVehicleModelRepository repository = new Data.Repositories.VehicleModelRepository(dataContext,
                CreateLogger<Data.Repositories.VehicleModelRepository>().Object, CreateMapper());

			VehicleMake vehicleMake = dataContext.VehicleMakes.First();

			// Act
			await repository.Save(new()
			{
				Active = true,
				Name = "Test",
				Make = vehicleMake
            });
			dataContext.SaveChanges();

			// Assert
			VehicleModel? vehicleModel = dataContext.VehicleModels.FirstOrDefault(f => f.Name.Equals("Test"));
			vehicleModel.Should().NotBeNull();
			vehicleModel!.MakeId.Should().Be(1);
			vehicleModel!.Name.Should().Be("Test");
			vehicleModel!.Active.Should().BeTrue();
			vehicleModel!.CreatedBy.Should().Be("testUser");
			vehicleModel!.CreatedDate.Date.Should().Be(DateTime.Now.Date);
            DisposeDataContext();
        }

		[Fact]
		public async void ItSavesUpdatedVehicleModel()
		{
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", []);
            IVehicleModelRepository repository = new Data.Repositories.VehicleModelRepository(dataContext,
                CreateLogger<Data.Repositories.VehicleModelRepository>().Object, CreateMapper());

            VehicleModel vehicleModel = dataContext.VehicleModels.First();
            vehicleModel.Name = "Test Update";
            vehicleModel.Active = false;

            // Act
            await repository.Save(vehicleModel);
            dataContext.SaveChanges();

            // Assert
            VehicleModel? vehicleModel1 = dataContext.VehicleModels.FirstOrDefault(f => f.Name.Equals("Test Update"));
            vehicleModel1.Should().NotBeNull();
            vehicleModel1!.Name.Should().Be("Test Update");
            vehicleModel1!.Active.Should().BeFalse();
            vehicleModel1!.ModifiedBy.Should().Be("testUser");
            vehicleModel1!.ModifiedDate!.Value.Date.Should().Be(DateTime.Now.Date);
            DisposeDataContext();
        }

		[Fact]
		public async void ItThrowsExceptionOnError() 
		{
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", new MockFailCommandInterceptor(
                command => command.CommandText.StartsWith(CommandConstants.INSERT),
                new Exception()
            ));
            IVehicleModelRepository repository = new Data.Repositories.VehicleModelRepository(dataContext,
                CreateLogger<Data.Repositories.VehicleModelRepository>().Object, CreateMapper());

            VehicleMake vehicleMake = dataContext.VehicleMakes.First();

            // Act
            await repository.Save(new()
            {
                Active = true,
                Name = "Test",
                Make = vehicleMake
            });
            Func<Task> act = async () => await dataContext.SaveChangesAsync();

            // Assert
            await act.Should().ThrowAsync<Exception>();
            DisposeDataContext();
        }

        #endregion
    }
}
