using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.PositionRepository
{
    public class GetByCode: TestBase
    {
		#region Test Methods

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData(" ")]
		public async void ItThrowsExceptionIfCodeIsInvalid(string? code) 
		{
			// Arrange
			IPositionRepository repository = new Data.Repositories.PositionRepository(CreateDbContext<CloudTimsDataContext>(),
				CreateLogger<Data.Repositories.PositionRepository>().Object, CreateMapper());

			// Act
			Func<Task> act = async () => await repository.GetByCode<Position>(code!);

			// Assert
			await act.Should().ThrowAsync<ArgumentException>();
			DisposeDataContext();
		}

		[Fact]
		public async void ItReturnsNullIfNotFound()
		{
            // Arrange
            IPositionRepository repository = new Data.Repositories.PositionRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.PositionRepository>().Object, CreateMapper());

			// Act
			Position? result = await repository.GetByCode<Position>("test");

			// Assert
			result.Should().BeNull();
            DisposeDataContext();
        }

		[Fact]
		public async void ItReturnsPosition()
		{
            // Arrange
            IPositionRepository repository = new Data.Repositories.PositionRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.PositionRepository>().Object, CreateMapper());

			// Act
			Position? result = await repository.GetByCode<Position>("SA");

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
            IPositionRepository repository = new Data.Repositories.PositionRepository(dataContext,
                CreateLogger<Data.Repositories.PositionRepository>().Object, CreateMapper());

			// Act
			Func<Task> act = async () => await repository.GetByCode<Position>("ee");

			// Assert
			await act.Should().ThrowAsync<Exception>();
            DisposeDataContext();
        }

        #endregion
    }
}
