using Arc.Dst.CloudTims.Api.Data.Entities;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data.DbInitialization
{
    public class StateDataSeeder: IDataSeeder
    {
        #region Public Methods

        public void Seed(ModelBuilder builder)
        {
            builder.Entity<State>().HasData(
                new { Id = 1, Abbreviation = "AL", Name = "Alabama",    Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 2, Abbreviation = "AK", Name="Alaska",       Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 3, Abbreviation = "AZ", Name="Arizona",      Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 4, Abbreviation = "AR", Name="Arkansas",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 5, Abbreviation = "CA", Name="California",   Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 6, Abbreviation = "CO", Name="Colorado",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 7, Abbreviation = "CT", Name="Connecticut",  Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 8, Abbreviation = "DE", Name="Deleware",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 9, Abbreviation = "FL", Name="Florida",      Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 10, Abbreviation = "GA", Name="Georgia",      Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 11, Abbreviation = "HI", Name="Hawaii",       Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 12, Abbreviation = "ID", Name="Idaho",        Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 13, Abbreviation = "IL", Name="Illinios",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 14, Abbreviation = "IN", Name="Indiana",      Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 15, Abbreviation = "IA", Name="Iowa",         Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 16, Abbreviation = "KS", Name = "Kansas",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 17, Abbreviation = "KY", Name="Kentucky",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 18, Abbreviation = "LA", Name="Louisiana",    Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 19, Abbreviation = "ME", Name="Maine",        Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 20, Abbreviation = "MD", Name="Maryland",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 21, Abbreviation = "MA", Name="Massachussetts", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 22, Abbreviation = "MI", Name="Michigan",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 23, Abbreviation = "MN", Name="Minnesota",    Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 24, Abbreviation = "MS", Name="Mississippi",  Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 25, Abbreviation = "MO", Name="Missouri",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 26, Abbreviation = "MT", Name="Montana",      Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 27, Abbreviation = "NE", Name="Nebraska",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 28, Abbreviation = "NV", Name="Nevada",       Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 29, Abbreviation = "NH", Name="New Hampshire",Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 30, Abbreviation = "NJ", Name="New Jersey",   Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 31, Abbreviation = "NM", Name="New Mexico",   Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 32, Abbreviation = "NY", Name="New York",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 33, Abbreviation = "NC", Name="North Carolina", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 34, Abbreviation = "ND", Name="North Dakota", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 35, Abbreviation = "OH", Name="Ohio",         Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 36, Abbreviation = "OK", Name="Oklahoma",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 37, Abbreviation = "OR", Name="Oregon",       Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 38, Abbreviation = "PA", Name="Pennsylvania", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 39, Abbreviation = "RI", Name="Rhode Island", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 40, Abbreviation = "SC", Name="South Carolina", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 41, Abbreviation = "SD", Name="South Dakota", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 42, Abbreviation = "TN", Name="Tennessee",    Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 43, Abbreviation = "TX", Name="Texas",        Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 44, Abbreviation = "UT", Name="Utah",         Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 45, Abbreviation = "VT", Name="Vermont",      Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 46, Abbreviation = "VA", Name="Virginia",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 47, Abbreviation = "WA", Name="Washington",   Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 48, Abbreviation = "WV", Name="West Virginia", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 49, Abbreviation = "WI", Name="Wisconsin",    Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 50, Abbreviation = "WY", Name="Wyoming",      Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 51, Abbreviation = "DC", Name="District of Columbia", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 52, Abbreviation = "AZ", Name="American Samoa", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 53, Abbreviation = "GU", Name="Guam",         Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 54, Abbreviation = "MP", Name="Northern Mariana Islands", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 55, Abbreviation = "PR", Name="Puerto Rico",  Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 56, Abbreviation = "VI", Name="U.S. Virgin Islands", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") }
            );
        }

        #endregion
    }
}
