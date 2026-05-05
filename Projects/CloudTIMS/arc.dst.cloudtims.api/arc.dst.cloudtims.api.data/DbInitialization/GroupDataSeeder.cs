using Arc.Dst.CloudTims.Api.Data.Entities;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data.DbInitialization
{
    public class GroupDataSeeder: IDataSeeder
    {
        #region Public Methods

        public void Seed(ModelBuilder builder) 
        {
            builder.Entity<Group>().HasData(
                new { Id = 1,  Code = "OM",  Name = "Operations Management",        Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 2,  Code = "RES", Name = "Response",                     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 3,  Code = "MC",  Name = "Mass Care",                    Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 4,  Code = "IDC", Name = "Individual Disaster Care",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 5,  Code = "REC", Name = "Recovery",                     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 6,  Code = "SS",  Name = "Staff Services",               Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 7,  Code = "LOG", Name = "Logistics",                    Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 8,  Code = "DST", Name = "Disaster Services Technology", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 9,  Code = "IP",  Name = "Information Planning",         Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 10, Code = "ER",  Name = "External Relations",           Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 11, Code = "FIN", Name = "Finance",                      Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") }
            );
        }

        #endregion
    }
}
