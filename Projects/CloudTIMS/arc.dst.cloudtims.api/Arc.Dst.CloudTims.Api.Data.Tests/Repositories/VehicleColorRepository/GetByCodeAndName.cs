using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.VehicleColorRepository
{
    public class GetByCodeAndName:TestBase
    {
        #region Test Methods

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async void ItThrowsExceptionIfCodeIsInvalid(string? code)
        {
            // Arrange
            IVehicleColorRepository repository = new Data.Repositories.VehicleColorRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.VehicleColorRepository>().Object, CreateMapper());

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            Func<Task> act = async () => await repository.GetByCodeAndName<VehicleColor>(code!, null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            await act.Should().ThrowAsync<ArgumentException>();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async void ItThrowsExceptionifNameIsInvalid(string? name)
        {
            // Arrange
            IVehicleColorRepository repository = new Data.Repositories.VehicleColorRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.VehicleColorRepository>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await repository.GetByCodeAndName<VehicleColor>("cd", name!);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>();
        }

        [Fact]
        public async void ItReturnsNullIfCodeAndNameDoNotExist()
        {
            // Arrange
            IVehicleColorRepository repository = new Data.Repositories.VehicleColorRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.VehicleColorRepository>().Object, CreateMapper());

            // Act
            VehicleColor? result = await repository.GetByCodeAndName<VehicleColor>("zz", "zzzz");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async void ItReturnsVehicleColorIfCodeAndNameExist()
        {
            // Arrange
            IVehicleColorRepository repository = new Data.Repositories.VehicleColorRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.VehicleColorRepository>().Object, CreateMapper());

            // Act
            VehicleColor? result = await repository.GetByCodeAndName<VehicleColor>("AM", "Amethyst");

            // Assert
            result.Should().NotBeNull();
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
            Func<Task> act = async () => await repository.GetByCodeAndName<VehicleColor>("ts", "team");

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
