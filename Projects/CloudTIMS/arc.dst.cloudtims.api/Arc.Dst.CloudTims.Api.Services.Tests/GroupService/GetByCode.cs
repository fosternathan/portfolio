using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.GroupService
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
			IGroupService service = new Services.GroupService(CreateLogger<Services.GroupService>().Object,
				new Mock<ICloudTimsUnitOfWork>().Object, new Mock<ISecurityService>().Object, CreateMapper());

			// Act
			Func<Task> act = async () => await service.GetByCode(code!);

			// Assert
			await act.Should().ThrowAsync<ArgumentException>();
		}

		[Fact]
		public async void ItReturnsNullIfNoGroupForCode() 
		{
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGroupRepository> repository) fakes = CreateRepository<IGroupRepository>();
            IGroupService service = new Services.GroupService(CreateLogger<Services.GroupService>().Object,
				fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

			fakes.repository.Setup(s => s.GetByCode<Group>("TS")).ReturnsAsync((Group?)null);

			// Act
			Group? result = await service.GetByCode("TS");

			// Assert
			result.Should().BeNull();
		}

		[Fact]
		public async void ItReturnsGroup()
		{
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGroupRepository> repository) fakes = CreateRepository<IGroupRepository>();
            IGroupService service = new Services.GroupService(CreateLogger<Services.GroupService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByCode<Group>("TS")).ReturnsAsync(new Group { Code = "TS", Active = true, Name = "Test" });

            // Act
            Group? result = await service.GetByCode("TS");

            // Assert
            result.Should().NotBeNull();
        }

		[Fact]
		public async void ItThrowsExceptionOnError() 
		{
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGroupRepository> repository) fakes = CreateRepository<IGroupRepository>();
            IGroupService service = new Services.GroupService(CreateLogger<Services.GroupService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

			fakes.repository.Setup(s => s.GetByCode<Group>("T1")).ThrowsAsync(new Exception());

			// Act
			Func<Task> act = async () => await service.GetByCode("T1");

			// Assert
			await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
