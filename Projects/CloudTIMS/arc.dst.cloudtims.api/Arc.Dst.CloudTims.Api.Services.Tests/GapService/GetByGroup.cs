using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.GapService
{
    public class GetByGroup:TestBase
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
			Func<Task> act = async () => await service.GetByGroup(groupId);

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

			fakes.repository.Setup(s => s.GetByGroup<Gap>(1)).ReturnsAsync([]);

			// Act
			IList<Gap> results = await service.GetByGroup(1);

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

            fakes.repository.Setup(s => s.GetByGroup<Gap>(1)).ReturnsAsync(new List<Gap> { new(), new() });

            // Act
            IList<Gap> results = await service.GetByGroup(1);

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

			fakes.repository.Setup(s => s.GetByGroup<Gap>(1)).ThrowsAsync(new Exception());

			// Act
			Func<Task> act = async () => await service.GetByGroup(1);

			// Assert
			await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
