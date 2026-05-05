using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.GapService
{
    public class GetByGroupAndActivity: TestBase
    {
		#region Test Methods

		[Theory]
		[InlineData(0)]
		[InlineData(-1)]
		public async void ItThrowsExceptionIfGroupIdIsInvalid(int groupId) 
		{
			// Arrange
			IGapService service = new Services.GapService(CreateLogger<Services.GapService>().Object, new Mock<ICloudTimsUnitOfWork>().Object,
				new Mock<ISecurityService>().Object, CreateMapper());

			// Act
			Func<Task> act = async () => await service.GetByGroupAndActivity(groupId, null);

			// Assert
			await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
		}

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async void ItThrowsExceptionIfActivityIdIsInvalid(int activityId)
        {
            // Arrange
            IGapService service = new Services.GapService(CreateLogger<Services.GapService>().Object, new Mock<ICloudTimsUnitOfWork>().Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await service.GetByGroupAndActivity(2, activityId);

            // Assert
            await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
        }

        [Fact]
        public async void ItReturnsEmptyCollectionIfNoResults()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGapRepository> repository) fakes = CreateRepository<IGapRepository>();
            IGapService service = new Services.GapService(CreateLogger<Services.GapService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            // Act
            IList<Gap> results = await service.GetByGroupAndActivity(2, 1);

            // Assert
            results.Should().BeEmpty();
        }

        [Fact]
        public async void ItReturnsGaps()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGapRepository> repository) fakes = CreateRepository<IGapRepository>();
            IGapService service = new Services.GapService(CreateLogger<Services.GapService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByGroupAndActivity<Gap>(2, 1)).ReturnsAsync(new List<Gap> { new(), new() });

            // Act
            IList<Gap> results = await service.GetByGroupAndActivity(2, 1);

            // Assert
            results.Should().NotBeEmpty();
            results.Count.Should().Be(2);
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGapRepository> repository) fakes = CreateRepository<IGapRepository>();
            IGapService service = new Services.GapService(CreateLogger<Services.GapService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByGroupAndActivity<Gap>(2, 1)).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.GetByGroupAndActivity(2, 1);

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
