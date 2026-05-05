using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.GapService
{
    public class GetByGroupActivityAndPosition: TestBase
    {
        #region Test Methods

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async void ItThrowsExceptionIfGroupIdIsInvalid(int groupId)
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGapRepository> repository) fakes = CreateRepository<IGapRepository>();
            IGapService service = new Services.GapService(CreateLogger<Services.GapService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await service.GetByGroupActivityAndPosition(groupId, null, 0);

            // Assert
            await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async void ItThrowsExceptionIfActivityIdIsInvalid(int activityId)
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGapRepository> repository) fakes = CreateRepository<IGapRepository>();
            IGapService service = new Services.GapService(CreateLogger<Services.GapService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await service.GetByGroupActivityAndPosition(2, activityId, 0);

            // Assert
            await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public async void ItThrowsExceptionIfPositionIdIsInvalid(int positionId)
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGapRepository> repository) fakes = CreateRepository<IGapRepository>();
            IGapService service = new Services.GapService(CreateLogger<Services.GapService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await service.GetByGroupActivityAndPosition(2, null, 0);

            // Assert
            await act.Should().ThrowAsync<ArgumentOutOfRangeException>();
        }

        [Fact]
        public async void ItReturnsNullIfNoGapWithCriteria()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGapRepository> repository) fakes = CreateRepository<IGapRepository>();
            IGapService service = new Services.GapService(CreateLogger<Services.GapService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            // Act
            Gap? result = await service.GetByGroupActivityAndPosition(2, null, 1);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async void ItReturnsGap()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGapRepository> repository) fakes = CreateRepository<IGapRepository>();
            IGapService service = new Services.GapService(CreateLogger<Services.GapService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByGroupActivityAndPosition<Gap>(1, null, 1)).ReturnsAsync(new Gap
            {
                Active = true,
            });

            // Act
            Gap? result = await service.GetByGroupActivityAndPosition(1, null, 1);

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGapRepository> repository) fakes = CreateRepository<IGapRepository>();
            IGapService service = new Services.GapService(CreateLogger<Services.GapService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByGroupActivityAndPosition<Gap>(1, null, 1)).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.GetByGroupActivityAndPosition(1, null, 1);

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
