using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Arc.Dst.CloudTims.Api.Data
{
    [ExcludeFromCodeCoverage]
    public class CloudTimsContextFactory: IDesignTimeDbContextFactory<CloudTimsDataContext>
    {
        #region Public Methods

        /// <summary>
        /// Creates a new db context at design time.
        /// </summary>
        /// <param name="args">Arguments passed for design time creation.</param>
        /// <returns>Db context that was created.</returns> 
        [ExcludeFromCodeCoverage]
        public CloudTimsDataContext CreateDbContext(string[] args)
        {
            // Build config
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../arc.dst.cloudtims.api"))
                .AddJsonFile("appsettings.Local.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<CloudTimsDataContext>();
            optionsBuilder.UseSqlServer(config["CloudTIMs_Database_ConnectionString"]);

#pragma warning disable CS8625 // Cannot convert null literal to non-nullable reference type.
            return new CloudTimsDataContext(optionsBuilder.Options, null);
#pragma warning restore CS8625 // Cannot convert null literal to non-nullable reference type.
        }

        #endregion
    }
}
