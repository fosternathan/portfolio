using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.PositionService
{
    public class GetAll: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItReturnsEmptyCollection() 
		{
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IPositionRepository> repository) fakes = CreateRepository<IPositionRepository>();
            IPositionService service = new Services.PositionService(CreateLogger<Services.PositionService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetAll<Position>()).ReturnsAsync(new List<Position>());

            // Act
            IList<Position> results = await service.GetAll();

			// Assert
			results.Should().BeEmpty();
		}

		[Fact]
		public async void ItReturnsPositions()
		{
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IPositionRepository> repository) fakes = CreateRepository<IPositionRepository>();
            IPositionService service = new Services.PositionService(CreateLogger<Services.PositionService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

			fakes.repository.Setup(s => s.GetAll<Position>()).ReturnsAsync(new List<Position>()
			{
				new(),
				new()
			});

            // Act
            IList<Position> results = await service.GetAll();

            // Assert
            results.Should().NotBeEmpty();
			results.Count.Should().Be(2);
        }

		[Fact]
		public async void ItThrowsExceptionOnError()
		{
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IPositionRepository> repository) fakes = CreateRepository<IPositionRepository>();
            IPositionService service = new Services.PositionService(CreateLogger<Services.PositionService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

			fakes.repository.Setup(s => s.GetAll<Position>()).ThrowsAsync(new Exception());

			// Act
			Func<Task> act = async () => await service.GetAll();

			// Assert
			await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
