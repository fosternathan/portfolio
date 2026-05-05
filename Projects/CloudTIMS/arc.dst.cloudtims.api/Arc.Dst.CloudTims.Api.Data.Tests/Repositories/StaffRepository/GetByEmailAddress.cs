using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Models;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.StaffRepository
{
    public class GetByEmailAddress: TestBase
    {
        #region Test Methods

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public async Task ItThrowsExceptionIfEmailAddressIsInvalid(string? emailAddress)
        {
            // Arrange
            IStaffRepository repository = new Data.Repositories.StaffRepository(CreateDbContext<CloudTimsDataContext>(), CreateLogger<Data.Repositories.StaffRepository>().Object,
                CreateMapper());

            // Act
            Func<Task> act = async () => await repository.GetByEmailAddress<Staff>(emailAddress!);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>();
            DisposeDataContext();
        }

        [Fact]
        public async Task ItReturnsNullIfEmailAddressDoesNotExist()
        {
            // Arrange
            CloudTimsDataContext context = CreateDbContext<CloudTimsDataContext>();
            IStaffRepository repository = new Data.Repositories.StaffRepository(context, CreateLogger<Data.Repositories.StaffRepository>().Object,
                CreateMapper());

            context.Staff.Add(new()
            {
                Active = true,
                EmailAddress = "test@test.com",
                FirstName = "Test",
                LastName = "User"
            });
            context.SaveChanges();

            // Act
            IList<Staff> results = await repository.GetByEmailAddress<Staff>("test1@test.edu");

            // Assert
            results.Should().BeEmpty();
            DisposeDataContext();
        }

        [Fact]
        public async Task ItReturnsStaffWithStaffEmailAddress()
        {
            // Arrange
            CloudTimsDataContext context = CreateDbContext<CloudTimsDataContext>();
            IStaffRepository repository = new Data.Repositories.StaffRepository(context, CreateLogger<Data.Repositories.StaffRepository>().Object,
                CreateMapper());

            context.Staff.Add(new()
            {
                Active = true,
                EmailAddress = "test@test.com",
                FirstName = "Test",
                LastName = "User"
            });
            context.SaveChanges();

            // Act
            IList<Staff> results = await repository.GetByEmailAddress<Staff>("test@test.com");

            // Assert
            results.Should().NotBeNull();
            DisposeDataContext();
        }

        [Fact]
        public async Task ItReturnsStaffWithDeploymentDrEmailAddress()
        {
            // Arrange
            CloudTimsDataContext context = CreateDbContext<CloudTimsDataContext>();
            IStaffRepository repository = new Data.Repositories.StaffRepository(context, CreateLogger<Data.Repositories.StaffRepository>().Object,
                CreateMapper());

            context.Staff.Add(new()
            {
                Active = true,
                FirstName = "Test",
                LastName = "User"
            });
            context.SaveChanges();
            context.StaffDeployments.Add(new()
            {
                Active = true,
                DrEmailAddress = "test@test.com",
                Staff = context.Staff.First()
            });
            context.SaveChanges();

            // Act
            IList<Staff> results = await repository.GetByEmailAddress<Staff>("test@test.com");

            // Assert
            results.Should().NotBeNull();
            results!.First().Deployments.Count.Should().Be(1);
            DisposeDataContext();
        }

        [Fact]
        public async Task ItReturnsEmptyCollectionIfEmailExistsButNotActive()
        {
            // Arrange
            CloudTimsDataContext context = CreateDbContext<CloudTimsDataContext>();
            IStaffRepository repository = new Data.Repositories.StaffRepository(context, CreateLogger<Data.Repositories.StaffRepository>().Object,
                CreateMapper());

            context.Staff.Add(new()
            {
                Active = false,
                EmailAddress = "test@test.com",
                FirstName = "Test",
                LastName = "User"
            });
            context.SaveChanges();

            // Act
            IList<Staff> results = await repository.GetByEmailAddress<Staff>("test@test.com");

            // Assert
            results.Should().BeEmpty();
            DisposeDataContext();
        }

        [Fact]
        public async Task ItReturnsStaffMemberWithDeployments()
        {
            // Arrange
            CloudTimsDataContext context = CreateDbContext<CloudTimsDataContext>();
            IStaffRepository repository = new Data.Repositories.StaffRepository(context, CreateLogger<Data.Repositories.StaffRepository>().Object,
                CreateMapper());

            context.Staff.Add(new()
            {
                Active = true,
                EmailAddress = "test@test.com",
                FirstName = "Test",
                LastName = "User"
            });
            context.SaveChanges();
            context.StaffDeployments.Add(new()
            {
                Active = true,
                Staff = context.Staff.First()
            });
            context.SaveChanges();

            // Act
            IList<Staff> results = await repository.GetByEmailAddress<Staff>("test@test.com");

            // Assert
            results.Should().NotBeNull();
            results!.First().Deployments.Count.Should().Be(1);
            DisposeDataContext();
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            CloudTimsDataContext context = CreateDbContext<CloudTimsDataContext>(string.Empty, new MockFailCommandInterceptor(
                command => command.CommandText.StartsWith(CommandConstants.SELECT),
                new Exception()));
            IStaffRepository repository = new Data.Repositories.StaffRepository(context, CreateLogger<Data.Repositories.StaffRepository>().Object,
                CreateMapper());

            // Act
            Func<Task> act = async () => await repository.GetByEmailAddress<Staff>("test1@test.com");

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
