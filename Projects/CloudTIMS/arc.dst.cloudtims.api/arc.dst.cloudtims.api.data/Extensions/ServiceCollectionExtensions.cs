using System.Diagnostics.CodeAnalysis;
using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Data.Repositories;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Arc.Dst.CloudTims.Api.Data.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class ServiceCollectionExtensions
    {
        #region Public Methods

        /// <summary>
        /// Sets the dependency injection up for this library.
        /// </summary>
        /// <param name="services">Services to register the library components with.</param>
        /// <param name="configuration">Settings for the site.</param>
        /// <returns>Services with the library components added.</returns>
        public static IServiceCollection AddData(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<CloudTimsDataContext>(options =>
            {
                options.UseSqlServer(configuration["CloudTIMs_Database_ConnectionString"]);
            });
            services.AddScoped<IDataContext, CloudTimsDataContext>();

            services.AddSingleton<ICloudTimsUnitOfWork, CloudTimsUnitOfWork>();

            services.AddTransient<IActivityRepository, ActivityRepository>();
            services.AddTransient<IApiKeyRepository, ApiKeyRepository>();
            services.AddTransient<IDocumentTypeRepository, DocumentTypeRepository>();
            services.AddTransient<IGapRepository, GapRepository>();
            services.AddTransient<IGroupRepository, GroupRepository>();
            services.AddTransient<IPositionRepository, PositionRepository>();
            services.AddTransient<IStaffRepository, StaffRepository>();
            services.AddTransient<IStateRepository, StateRepository>();
            services.AddTransient<IVehicleColorRepository, VehicleColorRepository>();
            services.AddTransient<IVehicleMakeRepository, VehicleMakeRepository>();
            services.AddTransient<IVehicleModelRepository, VehicleModelRepository>();

            return services;
        }

        #endregion
    }
}
