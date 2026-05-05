using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.ActivityService
{
    public class GetByCodeAndName: TestBase
    {
		#region Test Methods

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData("  ")]
		public async void ItThrowsAnExceptionIfCodeIsInvalid(string? code) 
		{
			// Arrange
			IActivityService service = new Services.ActivityService(CreateLogger<Services.ActivityService>().Object,
				new Mock<ICloudTimsUnitOfWork>().Object, new Mock<ISecurityService>().Object, CreateMapper());

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            Func<Task> act = async () => await service.GetByCodeAndName(code!, null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

			// Assert
			await act.Should().ThrowAsync<ArgumentException>();
        }

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData(" ")]
		public async void ItThrowsAnExceptionIfNameIsInvalid(string? name)
		{
			// Arrange
			IActivityService service = new Services.ActivityService(CreateLogger<Services.ActivityService>().Object,
				new Mock<ICloudTimsUnitOfWork>().Object, new Mock<ISecurityService>().Object, CreateMapper());

			// Act
			Func<Task> act = async () => await service.GetByCodeAndName("CA", name!);

			// Assert
			await act.Should().ThrowAsync<ArgumentException>();
		}

		[Fact]
		public async void ItReturnsNull()
		{
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IActivityRepository> repository) fakes = CreateRepository<IActivityRepository>();
            IActivityService service = new Services.ActivityService(CreateLogger<Services.ActivityService>().Object,
				fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

			fakes.repository.Setup(s => s.GetByCodeAndName<Activity>("TS", "Test")).ReturnsAsync((Activity?)null);

			// Act
			Activity? result = await service.GetByCodeAndName("TS", "Test");

			// Assert
			result.Should().BeNull();
		}

		[Fact]
		public async void ItReturnsActivity() 
		{
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IActivityRepository> repository) fakes = CreateRepository<IActivityRepository>();
            IActivityService service = new Services.ActivityService(CreateLogger<Services.ActivityService>().Object,
				fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

			fakes.repository.Setup(s => s.GetByCodeAndName<Activity>("TS", "Test")).ReturnsAsync(new Activity());

			// Act
			Activity? result = await service.GetByCodeAndName("TS", "Test");

			// Assert
			result.Should().NotBeNull();
		}

		[Fact]
		public async void ItThrowsExceptionOnError()
		{
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IActivityRepository> repository) fakes = CreateRepository<IActivityRepository>();
            IActivityService service = new Services.ActivityService(CreateLogger<Services.ActivityService>().Object,
				fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

			fakes.repository.Setup(s => s.GetByCodeAndName<Activity>("TS", "Test1")).ThrowsAsync(new Exception());

			// Act
			Func<Task> act = async () => await service.GetByCodeAndName("TS", "Test1");

			// Assert
			await act.Should().ThrowAsync<Exception>();
		}

        #endregion
    }
}
