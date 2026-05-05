using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Exceptions;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.GapService
{
    public class Save: TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItThrowsExceptionIfGapToSaveIsNull()
        {
            // Arrange
            IGapService service = new Services.GapService(CreateLogger<Services.GapService>().Object, new Mock<ICloudTimsUnitOfWork>().Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            Func<Task> act = async () => await service.Save(null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            await act.Should().ThrowAsync<ArgumentNullException>();
        }

        [Fact]
        public async void ItThrowsExceptionifGroupActivityAndPositionAlreadyExist()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGapRepository> repository) fakes = CreateRepository<IGapRepository>();
            IGapService service = new Services.GapService(CreateLogger<Services.GapService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByGroupActivityAndPosition<Gap>(1, null, 1)).ReturnsAsync(new Gap());

            // Act
            Func<Task> act = async () => await service.Save(new Gap
            {
                Active = true,
                GroupId = 1,
                PositionId = 1
            });

            // Assert
            await act.Should().ThrowAsync<ExistsAlreadyException>();
        }

        [Fact]
        public async void ItSavesGap()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGapRepository> repository) fakes = CreateRepository<IGapRepository>();
            IGapService service = new Services.GapService(CreateLogger<Services.GapService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            // Act
            await service.Save(new Gap
            {
                Active = true,
                GroupId = 1,
                PositionId = 1
            });

            // Assert
            fakes.repository.Verify(v => v.Save(It.IsAny<Data.Entities.Gap>()), Times.Once());
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGapRepository> repository) fakes = CreateRepository<IGapRepository>();
            IGapService service = new Services.GapService(CreateLogger<Services.GapService>().Object, fakes.unitOfWork.Object,
                new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.Save(It.IsAny<Data.Entities.Gap>())).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.Save(new Gap
            {
                Active = true,
                GroupId = 1,
                PositionId = 1
            });

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
