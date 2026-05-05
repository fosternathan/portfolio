using Arc.Dst.CloudTims.Api.Data.Entities;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data.DbInitialization
{
    public class ActivityDataSeeder: IDataSeeder
    {
        #region Public Methods

        public void Seed(ModelBuilder builder)
        {
            builder.Entity<Activity>().HasData(
                new { Id = 1,  Code = "GEN",    Name = "Generalist",                Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 2,  Code = "DI",     Name = "Disability Integration",    Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 3,  Code = "DAT",    Name = "Disaster Action Team",      Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 4,  Code = "FF",     Name = "Feeding",                   Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 5,  Code = "SH",     Name = "Sheltering",                Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 6,  Code = "DES",    Name = "Distribution of Emergency Supplies", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 7,  Code = "REU",    Name = "Reunification",             Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 8,  Code = "DSC",    Name = "Disaster Spiritual Care",   Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 9,  Code = "DMH",    Name = "Disaster Mental Health",    Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 10, Code = "DHS",    Name = "Disaster Health Services",  Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 11, Code = "CARE",   Name = "Client Care Program",       Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 12, Code = "CM",     Name = "Community Recovery",        Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 13, Code = "REV",    Name = "Reviewer",                  Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 14, Code = "TR",     Name = "Training",                  Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 15, Code = "LCV",    Name = "Local Community Volunteer", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 16, Code = "SPS",    Name = "Staff Planning & Support",  Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 17, Code = "EBV",    Name = "Event-Based Volunteer",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 18, Code = "SR",     Name = "Staff Relations",           Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 19, Code = "FAC",    Name = "Facilities",                Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 20, Code = "TRA",    Name = "Transportation",            Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 21, Code = "SU",     Name = "Supply",                    Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 22, Code = "IKD",    Name = "In-Kind Donations",         Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 23, Code = "PRO",    Name = "Procurement",               Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 24, Code = "LSAP",   Name = "Life, Safety & Asset Protection", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 25, Code = "WH",     Name = "Warehousing",               Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 26, Code = "CM",     Name = "Communications",            Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 27, Code = "CO",     Name = "Computer Operations",       Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 28, Code = "NET",    Name = "Networking",                Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 29, Code = "CS",     Name = "Customer Service",          Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 30, Code = "DA",     Name = "Disaster Assessment",       Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 31, Code = "GO",     Name = "Government Operations",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 32, Code = "PA",     Name = "Public Affairs",            Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 33, Code = "CEP",    Name = "Community Engagement & Partnerships", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 34, Code = "APAT",   Name = "Advanced Public Affairs Team", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 35, Code = "FR",     Name = "Fundraising",               Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") }
            );
        }

        #endregion
    }
}
