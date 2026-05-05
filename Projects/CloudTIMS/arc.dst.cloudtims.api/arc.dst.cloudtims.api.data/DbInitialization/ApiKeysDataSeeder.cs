using Arc.Dst.CloudTims.Api.Data.Entities;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data.DbInitialization
{
    public class ApiKeysDataSeeder: IDataSeeder
    {
        #region Public Methods

        public void Seed(ModelBuilder builder)
        {
            builder.Entity<ApiKey>().HasData(
                new { Id = 1, Key = "tYMIVDrxDw0PWXd33xVrpTER3zE4KYfEFOLUnPzz17ZrenTz", OwnerName = "Cloud TIMS UI", Active = true, Deleted = false, CreatedBy = "dbseeder", CreatedDate = DateTime.Parse("2/7/2024") }
            );
        }

        #endregion
    }
}
