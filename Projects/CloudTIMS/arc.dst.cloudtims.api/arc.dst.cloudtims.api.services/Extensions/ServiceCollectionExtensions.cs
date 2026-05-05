using System.Diagnostics.CodeAnalysis;
using Arc.Dst.CloudTims.Api.Data.Extensions;
using Arc.Dst.CloudTims.Api.Services.Authentication;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Mappings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Arc.Dst.CloudTims.Api.Services.Extensions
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
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddData(configuration);

            services.AddAutoMapper(typeof(ApiKeyProfile));

            services.AddScoped<IActivityService, ActivityService>();
            services.AddScoped<IApiKeyService, ApiKeyService>();
            services.AddScoped<IDocumentTypeService, DocumentTypeService>();
            services.AddScoped<IGapService, GapService>();
            services.AddScoped<IGroupService, GroupService>();
            services.AddScoped<IPositionService, PositionService>();
            services.AddScoped<ISecurityService, SecurityService>();
            services.AddScoped<IStaffService, StaffService>();
            services.AddScoped<IStateService, StateService>();
            services.AddScoped<IVehicleColorService, VehicleColorService>();
            services.AddScoped<IVehicleMakeService, VehicleMakeService>();
            services.AddScoped<IVehicleModelService, VehicleModelService>();

            return services;
        }

        #endregion
    }
}
