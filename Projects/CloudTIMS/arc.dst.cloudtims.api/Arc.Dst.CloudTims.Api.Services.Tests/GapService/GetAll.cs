using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.GapService
{
    public class GetAll: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItReturnsEmptyCollectionIfNoGaps() 
		{
			// Arrange
			(Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IGapRepository> repository) fakes = CreateRepository<IGapRepository>();
			IGapService service = new Services.GapService(CreateLogger<Services.GapService>().Object, fakes.unitOfWork.Object,
				new Mock<ISecurityService>().Object, CreateMapper());

			fakes.repository.Setup(s => s.GetAll<Gap>()).ReturnsAsync(new List<Gap>());

			// Act
			IList<Gap> results = await service.GetAll();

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

			fakes.repository.Setup(s => s.GetAll<Gap>()).ReturnsAsync(new List<Gap>
			{
				new(),
				new()
			});

			// Act
			IList<Gap> results = await service.GetAll();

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

			fakes.repository.Setup(s => s.GetAll<Gap>()).ThrowsAsync(new Exception());

			// Act
			Func<Task> act = service.GetAll;

			// Assert
			await act.Should().ThrowAsync<Exception>();
		}

        #endregion
    }
}