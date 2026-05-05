using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Exceptions;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.PositionService
{
    public class Save: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItThrowsExceptionIfPositionIsNull() 
		{
			// Arrange
			IPositionService service = new Services.PositionService(CreateLogger<Services.PositionService>().Object,
				new Mock<ICloudTimsUnitOfWork>().Object, new Mock<ISecurityService>().Object, CreateMapper());

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            Func<Task> act = async () => await service.Save(null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            await act.Should().ThrowAsync<ArgumentNullException>();
        }

        [Fact]
        public async void ItThrowsExceptionIfPositionCodeAlreadyExists()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IPositionRepository> repository) fakes = CreateRepository<IPositionRepository>();
            IPositionService service = new Services.PositionService(CreateLogger<Services.PositionService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByCode<Position>("Ts")).ReturnsAsync(new Position());

            // Act
            Func<Task> act = async () => await service.Save(new Position { Code = "Ts" });

            // Assert
            await act.Should().ThrowAsync<ExistsAlreadyException>();
        }

        [Fact]
        public async void ItSavesPosition()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IPositionRepository> repository) fakes = CreateRepository<IPositionRepository>();
            IPositionService service = new Services.PositionService(CreateLogger<Services.PositionService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());


            // Act
            await service.Save(new Position
            {
                Active = true,
                Code = "TS",
                Name = "Test"
            });

            // Assert
            fakes.repository.Verify(v => v.Save(It.IsAny<Data.Entities.Position>()), Times.Once);
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IPositionRepository> repository) fakes = CreateRepository<IPositionRepository>();
            IPositionService service = new Services.PositionService(CreateLogger<Services.PositionService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.Save(It.IsAny<Data.Entities.Position>())).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.Save(new Position { Code = "Ts" });

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
