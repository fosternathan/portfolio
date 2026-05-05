using Arc.Dst.CloudTims.Api.Data.Entities;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data.DbInitialization
{
    public class PersonnelClassificationDataSeeder: IDataSeeder
    {
        #region Public Methods

        public void Seed(ModelBuilder builder)
        {
            builder.Entity<PersonnelClassification>().HasData(
                new { Id = 1, Name = "Volunteer",                   Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 2, Name = "Chapter Employee",            Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 3, Name = "National Employee",           Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 4, Name = "National Disaster Reserve",   Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 5, Name = "Other",                       Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") }
            );
        }

        #endregion
    }
}
