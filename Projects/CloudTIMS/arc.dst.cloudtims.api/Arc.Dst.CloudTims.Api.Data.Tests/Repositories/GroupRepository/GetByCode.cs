using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.GroupRepository
{
    public class GetByCode: TestBase
    {
		#region Test Methods

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData("  ")]
		public async void ItThrowsExceptionIfCodeIsInvalid(string? code) 
		{
			// Arrange
			IGroupRepository repository = new Data.Repositories.GroupRepository(CreateDbContext<CloudTimsDataContext>(),
				CreateLogger<Data.Repositories.GroupRepository>().Object, CreateMapper());

			// Act
			Func<Task> act = async () => await repository.GetByCode<Group>(code!);

			// Assert
			await act.Should().ThrowAsync<ArgumentException>();
			DisposeDataContext();
		}

		[Fact]
		public async void ItReturnsNullIfNoResults()
		{
            // Arrange
            IGroupRepository repository = new Data.Repositories.GroupRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.GroupRepository>().Object, CreateMapper());

			// Act
			Group? result = await repository.GetByCode<Group>("TS");

			// Assert
			result.Should().BeNull();
			DisposeDataContext();
        }

		[Fact]
		public async void ItReturnsGroup()
		{
            // Arrange
            IGroupRepository repository = new Data.Repositories.GroupRepository(CreateDbContext<CloudTimsDataContext>(),
                CreateLogger<Data.Repositories.GroupRepository>().Object, CreateMapper());

            // Act
            Group? result = await repository.GetByCode<Group>("DST");

            // Assert
            result.Should().NotBeNull();
			result!.Code.Should().Be("DST");
			result!.Name.Should().Be("Disaster Services Technology");
			result!.Active.Should().BeTrue();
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
            IGroupRepository repository = new Data.Repositories.GroupRepository(dataContext,
                CreateLogger<Data.Repositories.GroupRepository>().Object, CreateMapper());

			// Act
			Func<Task> act = async () => await repository.GetByCode<Group>("CD");

			// Assert
			await act.Should().ThrowAsync<Exception>();
            DisposeDataContext();
        }

        #endregion
    }
}
