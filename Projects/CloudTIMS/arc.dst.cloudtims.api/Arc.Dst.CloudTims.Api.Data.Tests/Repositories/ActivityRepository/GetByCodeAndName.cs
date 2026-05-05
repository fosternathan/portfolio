using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.ActivityRepository
{
    public class GetByCodeAndName: TestBase
    {
		#region Test Methods

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData(" ")]
		public async void ItThrowsExceptionIfInvalidCode(string? code) 
		{
			// Arrange
			IActivityRepository repository = new Data.Repositories.ActivityRepository(CreateDbContext<CloudTimsDataContext>(),
				CreateLogger<Data.Repositories.ActivityRepository>().Object, CreateMapper());
	
			// Act
			Func<Task> act = async () => await repository.GetByCodeAndName<Activity>(code!, "test");

			// Assert
			await act.Should().ThrowAsync<ArgumentException>();
            DisposeDataContext();                
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async void ItThrowsExceptionIfInvalidName(string? name)
		{
            // Arrange
            IActivityRepository repository = new Data.Repositories.ActivityRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.ActivityRepository>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await repository.GetByCodeAndName<Activity>("CC", name!);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>();
            DisposeDataContext();
        }

        [Fact]
        public async void ItReturnsNullIfNoResults()
        {
            // Arrange
            IActivityRepository repository = new Data.Repositories.ActivityRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.ActivityRepository>().Object, CreateMapper());

            // Act
            Activity? result = await repository.GetByCodeAndName<Activity>("CC", "CC");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async void ItReturnsActivity()
        {
            // Arrange
            IActivityRepository repository = new Data.Repositories.ActivityRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.ActivityRepository>().Object, CreateMapper());

            // Act
            Activity? result = await repository.GetByCodeAndName<Activity>("GEN", "Generalist");

            // Assert
            result.Should().NotBeNull();
            result!.Name.Should().Be("Generalist");
            result!.Code.Should().Be("GEN");
            result!.Active.Should().BeTrue();
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", new MockFailCommandInterceptor(
                command => command.CommandText.StartsWith(CommandConstants.SELECT),
                new Exception()
             ));
            IActivityRepository repository = new Data.Repositories.ActivityRepository(dataContext,
                CreateLogger<Data.Repositories.ActivityRepository>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await repository.GetByCodeAndName<Activity>("GEN", "Generalist");

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
