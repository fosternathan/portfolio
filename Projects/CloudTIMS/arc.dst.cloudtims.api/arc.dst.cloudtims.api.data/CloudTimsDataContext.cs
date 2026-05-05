using System.Diagnostics.CodeAnalysis;
using Arc.Dst.CloudTims.Api.Data.Entities;
using Common.Data.GenericRepository;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data
{
    [ExcludeFromCodeCoverage]
    public class CloudTimsDataContext(DbContextOptions<CloudTimsDataContext> options, IHttpContextAccessor httpContextAccessor) 
        : AuditableDataContext<CloudTimsDataContext>(options, httpContextAccessor), IDataContext
    {
        #region DbSets

        public DbSet<Activity> Activities { get; set; }

        public DbSet<ApiKey> ApiKeys { get; set; }

        public DbSet<DisasterResponse> DisasterResponses { get; set; }

        public DbSet<DocumentType> DocumentTypes { get; set; }

        public DbSet<DrStaffGap> DrStaffGaps { get; set; }

        public DbSet<Gap> Gaps { get; set; }

        public DbSet<Group> Groups { get; set; }

        public DbSet<PersonnelClassification> PersonnelClassifications { get; set; }

        public DbSet<Position> Positions { get; set; }

        public DbSet<Role> Roles { get; set; }

        public DbSet<Staff> Staff { get; set; }

        public DbSet<StaffDeployment> StaffDeployments { get; set; }

        public DbSet<StaffingCategory> StaffingCategories { get; set; }

        public DbSet<State> States { get; set; }

        public DbSet<VehicleColor> VehicleColors { get; set; }

        public DbSet<VehicleMake> VehicleMakes { get; set; }

        public DbSet<VehicleModel> VehicleModels { get; set; }

        #endregion

        #region Protected Methods

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

        #endregion
    }
}
