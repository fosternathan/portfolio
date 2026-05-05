using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.VehicleModelRepository
{
    public class GetAll: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItReturnsEmptyCollectionIfNoResults() 
		{
			// Arrange
			CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>();
			IVehicleModelRepository repository = new Data.Repositories.VehicleModelRepository(dataContext,
				CreateLogger<Data.Repositories.VehicleModelRepository>().Object, CreateMapper());

			dataContext.VehicleModels.RemoveRange(dataContext.VehicleModels);
			dataContext.SaveChanges();

			// Act
			IList<VehicleModel> results = await repository.GetAll<VehicleModel>();

			// Assert
			results.Should().BeEmpty();
            DisposeDataContext();
        }

		[Fact]
		public async void ItReturnsVehicleModels() 
		{ 
			// Arrange
			IVehicleModelRepository repository = new Data.Repositories.VehicleModelRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.VehicleModelRepository>().Object, CreateMapper());

			// Act
			IList<VehicleModel> results = await repository.GetAll<VehicleModel>();

			// Assert
			results.Should().NotBeEmpty();
			results.Count.Should().Be(848);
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
            IVehicleModelRepository repository = new Data.Repositories.VehicleModelRepository(dataContext,
                CreateLogger<Data.Repositories.VehicleModelRepository>().Object, CreateMapper());

			// Act
			Func<Task> act = async () => await repository.GetAll<VehicleModel>();

			// Assert
			await act.Should().ThrowAsync<Exception>();
            DisposeDataContext();
        }

        #endregion
    }
}
