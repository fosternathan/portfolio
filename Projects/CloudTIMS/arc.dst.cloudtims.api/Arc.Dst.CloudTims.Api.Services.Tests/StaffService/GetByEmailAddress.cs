using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.StaffService
{
    public class GetByEmailAddress: TestBase
    {
        #region Test Methods

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("  ")]
        public async void ItThrowsExceptionIfEmailAddressIsInvalid(string? emailAddress)
        {
            // Arrange
            IStaffService service = new Services.StaffService(CreateLogger<Services.StaffService>().Object, 
                new Mock<ICloudTimsUnitOfWork>().Object, new Mock<ISecurityService>().Object, CreateMapper());

            // Act
            Func<Task> act = async () => await service.GetByEmailAddress(emailAddress!);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>();
        }

        [Fact]
        public async void ItReturnsNullIfNoStaffMatchEmailAddress()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IStaffRepository> repository) fakes = CreateRepository<IStaffRepository>();
            IStaffService service = new Services.StaffService(CreateLogger<Services.StaffService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByEmailAddress<Staff>("email1@emailaddress.com")).ReturnsAsync(new List<Staff>() { });

            // Act
            IList<Staff> results = await service.GetByEmailAddress("email@emailaddress.com");

            // Assert
            results.Should().BeEmpty();
        }

        [Fact]
        public async void ItReturnsResults()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IStaffRepository> repository) fakes = CreateRepository<IStaffRepository>();
            IStaffService service = new Services.StaffService(CreateLogger<Services.StaffService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByEmailAddress<Staff>("email@emailaddress.com")).ReturnsAsync(new List<Staff>()
            {
                new(),
                new()
            });

            // Act
            IList<Staff> results = await service.GetByEmailAddress("email@emailaddress.com");

            // Assert
            results.Count.Should().Be(2);
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            (Mock<ICloudTimsUnitOfWork> unitOfWork, Mock<IStaffRepository> repository) fakes = CreateRepository<IStaffRepository>();
            IStaffService service = new Services.StaffService(CreateLogger<Services.StaffService>().Object,
                fakes.unitOfWork.Object, new Mock<ISecurityService>().Object, CreateMapper());

            fakes.repository.Setup(s => s.GetByEmailAddress<Staff>("email@emailaddress.com")).ThrowsAsync(new Exception());

            // Act
            Func<Task> act = async () => await service.GetByEmailAddress("email@emailaddress.com");

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
