using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.VehicleModelRepository
{
    public class GetByNameAndMakeId: TestBase
    {
		#region Test Methods

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData("  ")]
		public async void ItThrowsExceptionIfNameIsInvalid(string? name) 
		{
			// Arrange
			IVehicleModelRepository repository = new Data.Repositories.VehicleModelRepository(CreateDbContext<CloudTimsDataContext>(),
				CreateLogger<Data.Repositories.VehicleModelRepository>().Object, CreateMapper());

			// Act
			Func<Task> act = async () => await repository.GetByNameAndMakeId<VehicleModel>(name!, 0);

			// Assert
			await act.Should().ThrowAsync<ArgumentException>();
		}

		[Theory]
		[InlineData(0)]
		[InlineData(-10)]
		public async void ItThrowsExceptionIfMakeIdIsInvalid(int makeId)
		{
            // Arrange
            IVehicleModelRepository repository = new Data.Repositories.VehicleModelRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.VehicleModelRepository>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await repository.GetByNameAndMakeId<VehicleModel>("Honad", makeId);

            // Assert
            await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
			DisposeDataContext();
        }

		[Fact]
		public async void ItReturnsNullIfNoResults()
		{
			// Arrange
			IVehicleModelRepository repository = new Data.Repositories.VehicleModelRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.VehicleModelRepository>().Object, CreateMapper());

			// Act
			VehicleModel? result = await repository.GetByNameAndMakeId<VehicleModel>("test", 1);

			// Assert
			result.Should().BeNull();
            DisposeDataContext();
        }

		[Fact]
		public async void ItReturnsVehicleModel()
		{
            // Arrange
            IVehicleModelRepository repository = new Data.Repositories.VehicleModelRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.VehicleModelRepository>().Object, CreateMapper());

            // Act
            VehicleModel? result = await repository.GetByNameAndMakeId<VehicleModel>("Vigor", 1);

			// Assert
			result.Should().NotBeNull();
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
            Func<Task> act = async () => await repository.GetByNameAndMakeId<VehicleModel>("Vigor", 1);

			// Assert
			await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
