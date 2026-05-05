using Arc.Dst.CloudTims.Api.Data.Entities;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data.DbInitialization
{
    public class VehicleColorDataSeeder: IDataSeeder
    {
        #region Public Methods

        public void Seed(ModelBuilder builder)
        {
            builder.Entity<VehicleColor>().HasData(
                new { Id = 1, Code = "AM", Name = "Amethyst",   Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 2, Code = "BG", Name = "Beige",      Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 3, Code = "BL", Name = "Black",      Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 4, Code = "BU", Name = "Blue",       Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 5, Code = "DB", Name = "Blue, Dark", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 6, Code = "LB", Name = "Blue, Light",Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 7, Code = "BZ", Name = "Bronze",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 8, Code = "BR", Name = "Brown",      Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 9, Code = "CA", Name = "Camouflage", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 10, Code = "CH", Name = "Chrome",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 11, Code = "CO", Name = "Copper",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 12, Code = "CR", Name = "Cream",      Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 13, Code = "GO", Name = "Gold",       Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 14, Code = "GA", Name = "Gray",       Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 15, Code = "GR", Name = "Green",      Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 16, Code = "DG", Name = "Green, Dark", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 17, Code = "LG", Name = "Green, Light", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 18, Code = "LA", Name = "Lavender",   Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 19, Code = "MA", Name = "Maroon",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 20, Code = "MU", Name = "Mauve",      Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 21, Code = "MC", Name = "Multi-Color", Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 22, Code = "OR", Name = "Orange",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 23, Code = "PI", Name = "Pink",       Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 24, Code = "PR", Name = "Purple",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 25, Code = "RD", Name = "Red",        Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 26, Code = "SL", Name = "Silver",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 27, Code = "TA", Name = "Tan",        Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 28, Code = "TP", Name = "Taupe",      Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 29, Code = "TL", Name = "Teal",       Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 30, Code = "TW", Name = "Turquoise",  Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 31, Code = "WH", Name = "White",      Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") },
                new { Id = 32, Code = "YL", Name = "Yellow",     Active = true, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") }
            );
        }

        #endregion
    }
}
