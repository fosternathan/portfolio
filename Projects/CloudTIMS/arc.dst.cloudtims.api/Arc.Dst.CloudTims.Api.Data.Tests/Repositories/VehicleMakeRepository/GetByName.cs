using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.VehicleMakeRepository
{
    public class GetByName: TestBase
    {
        #region Test Methods

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public async void ItThrowsExceptionifNameIsInvalid(string? name)
        {
            // Arrange
            IVehicleMakeRepository repository = new Data.Repositories.VehicleMakeRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.VehicleMakeRepository>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await repository.GetByName<VehicleMake>(name!);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>();
        }

        [Fact]
        public async void ItReturnsNullIfNoResults()
        {
            // Arrange
            IVehicleMakeRepository repository = new Data.Repositories.VehicleMakeRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.VehicleMakeRepository>().Object, CreateMapper());

            // Act
            VehicleMake? result = await repository.GetByName<VehicleMake>("test");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async void ItReturnsVehicleMake()
        {
            // Arrange
            IVehicleMakeRepository repository = new Data.Repositories.VehicleMakeRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.VehicleMakeRepository>().Object, CreateMapper());

            // Act
            VehicleMake? result = await repository.GetByName<VehicleMake>("Honda");

            // Assert
            result.Should().NotBeNull();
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
            Func<Task> act = async () => await repository.GetByName<VehicleMake>("error");

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
