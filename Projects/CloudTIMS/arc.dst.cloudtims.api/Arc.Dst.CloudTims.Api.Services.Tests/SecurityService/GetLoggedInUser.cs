using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Authentication.Models;
using Arc.Dst.CloudTims.Api.Services.Models;
using FluentAssertions;
using Moq;

namespace Arc.Dst.CloudTims.Api.Services.Tests.SecurityService
{
    public class GetLoggedInUser : TestBase
    {
        #region Test Methods

        [Fact]
        public async void ItReturnsNullIfThereAreNoStaffWithEmailAddress()
        {
            // Arrange
            Mock<IStaffRepository> repository = new();
            ISecurityService service = new Authentication.SecurityService(CreateLogger<Authentication.SecurityService>().Object, CreateHttpContextAccessor("test@test.com"), CreateMapper(),
                repository.Object);

            repository.Setup(s => s.GetByEmailAddress<Staff>("test@test.com")).ReturnsAsync(new List<Staff>());

            // Act
            User? result = await service.GetLoggedInUser();

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async void ItReturnsResultIfStaffEmailAddressMatchesAndIsLFCUser()
        {
            // Arrange
            Mock<IStaffRepository> repository = new();
            ISecurityService service = new Authentication.SecurityService(CreateLogger<Authentication.SecurityService>().Object, CreateHttpContextAccessor("test@test.com"), CreateMapper(),
                repository.Object);

            repository.Setup(s => s.GetByEmailAddress<Staff>("test@test.com")).ReturnsAsync(new List<Staff>()
            {
                new()
                {
                    EmailAddress = "test@test.com",
                    Active = true,
                    RoleId = 1
                }
            });

            // Act
            User? result = await service.GetLoggedInUser();

            // Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async void ItReturnsResultIfDrEmailAddressMatchesAndIsDstUser()
        {
            // Arrange
            Mock<IStaffRepository> repository = new();
            ISecurityService service = new Authentication.SecurityService(CreateLogger<Authentication.SecurityService>().Object, CreateHttpContextAccessor("test@test.com"), CreateMapper(),
                repository.Object);

            repository.Setup(s => s.GetByEmailAddress<Staff>("test@test.com")).ReturnsAsync(new List<Staff>()
            {
                new()
                {
                    Active = true,
                    Deployments = new List<StaffDeployment>()
                    {
                        new() { Active = true, DrEmailAddress = "test@test.com", DeployDate = DateTime.Now.AddDays(-2), RoleId = 2 }
                    }
                }
            });

            // Act
            User? result = await service.GetLoggedInUser();

            // Assert
            result.Should().NotBeNull();
        }

        #endregion
    }
}
