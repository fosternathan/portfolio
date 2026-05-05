using System.Security.Cryptography.Xml;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Common.Data.EntityFramework.Test;
using FluentAssertions;

namespace Arc.Dst.CloudTims.Api.Data.Tests.Repositories.PositionRepository
{
    public class Save: TestBase
    {
		#region Test Methods

		[Fact]
		public async void ItThrowsExceptionIfPositionToSaveIsNull() 
		{
			// Arrange
			IPositionRepository repository = new Data.Repositories.PositionRepository(CreateDbContext<CloudTimsDataContext>(),
				CreateLogger<Data.Repositories.PositionRepository>().Object, CreateMapper());

            // Act
#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            Func<Task> act = async () => await repository.Save(null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.

            // Assert
            await act.Should().ThrowAsync<ArgumentNullException>();
            DisposeDataContext();
        }

        [Fact]
        public async void ItSavesInsertedPosition()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", []);
            IPositionRepository repository = new Data.Repositories.PositionRepository(dataContext,
                CreateLogger<Data.Repositories.PositionRepository>().Object, CreateMapper());

            // Act
            await repository.Save(new()
            {
                Active = true,
                Code = "TS",
                Name = "Test"
            });
            dataContext.SaveChanges();

            // Assert
            Entities.Position? position = dataContext.Positions.FirstOrDefault(f => f.Code.Equals("TS"));
            position.Should().NotBeNull();
            position!.Name.Should().Be("Test");
            position!.CreatedBy.Should().Be("testUser");
            position!.CreatedDate.Date.Should().Be(DateTime.Now.Date);
            DisposeDataContext();
        }

        [Fact]
        public async void ItSaveUpdatedPosition()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", []);
            IPositionRepository repository = new Data.Repositories.PositionRepository(dataContext,
                CreateLogger<Data.Repositories.PositionRepository>().Object, CreateMapper());

            Entities.Position positionToUpdate = dataContext.Positions.First();
            positionToUpdate.Name = "Test Update";
            positionToUpdate.Active = false;

            // Act
            await repository.Save(positionToUpdate);
            dataContext.SaveChanges();

            // Assert
            Entities.Position? position = dataContext.Positions.FirstOrDefault(f => f.Name.Equals("Test Update"));
            position.Should().NotBeNull();
            position!.Name.Should().Be("Test Update");
            position!.Active.Should().BeFalse();
            position!.ModifiedBy.Should().Be("testUser");
            position!.ModifiedDate!.Value.Date.Should().Be(DateTime.Now.Date);
            DisposeDataContext();
        }

        [Fact]
        public async void ItThrowsExceptionOnError()
        {
            // Arrange
            CloudTimsDataContext dataContext = CreateDbContext<CloudTimsDataContext>("testUser", new MockFailCommandInterceptor(
                command => command.CommandText.StartsWith(CommandConstants.INSERT),
                new Exception()
            ));
            IPositionRepository repository = new Data.Repositories.PositionRepository(dataContext,
                CreateLogger<Data.Repositories.PositionRepository>().Object, CreateMapper());

            // Act
            await repository.Save(new()
            {
                Active = true,
                Code = "TS",
                Name = "Test"
            });
            Func<Task> act = async () => await dataContext.SaveChangesAsync();

            // Assert
            await act.Should().ThrowAsync<Exception>();
        }

        #endregion
    }
}
