using System.Diagnostics.CodeAnalysis;

namespace Arc.Dst.CloudTims.Api.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class CorsExtensions
    {
        #region Public Methods

        /// <summary>
        /// Adds the CORs setup to the services collection.
        /// </summary>
        /// <param name="services">Collection to add to.</param>
        /// <param name="configuration">Configuration to get settings from.</param>
        /// <returns>Services with the CORs setup added.</returns>
        public static IServiceCollection SetupApiCors(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.WithOrigins(configuration.GetValue<string>("AllowedHosts") ?? string.Empty);
                    policy.WithHeaders("Authorization", "X-API-KEY");
                });
            });

            return services;
        }

        #endregion
    }
}
