using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.PositionService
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
            IPositionService service = new Services.PositionService(CreateLogger<Services.PositionService>().Object,
                new Mock<ICloudTimsUnitOfWork>().Object, new Mock<ISecurityService>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await service.GetByCode(code!);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>();
        }

        [Fact]
        public async void ItReturnsNull()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IPositionRepository> repository) fakes = CreateRepository<IPositionRepository>();
            IPositionService service = new Services.PositionService(CreateLogger<Services.PositionService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByCode<Position>("TS")).ReturnsAsync((Position?)null);

            // Act
            Position? result = await service.GetByCode("TS");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async void ItReturnsPosition()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IPositionRepository> repository) fakes = CreateRepository<IPositionRepository>();
            IPositionService service = new Services.PositionService(CreateLogger<Services.PositionService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByCode<Position>("TS")).ReturnsAsync(new Position
            {
                Active = true,
                Code = "TS",
                Name = "Test"
            });

            // Act
            Position? result = await service.GetByCode("TS");

            // Assert
            result.Should().NotBeNull();
            result!.Active.Should().BeTrue();
            result!.Code.Should().Be("TS");
            result!.Name.Should().Be("Test");
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IPositionRepository> repository) fakes = CreateRepository<IPositionRepository>();
            IPositionService service = new Services.PositionService(CreateLogger<Services.PositionService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByCode<Position>("TS")).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.GetByCode("TS");

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
