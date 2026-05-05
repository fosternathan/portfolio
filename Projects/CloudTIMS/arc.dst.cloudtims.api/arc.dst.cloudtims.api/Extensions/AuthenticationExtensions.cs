using System.Diagnostics.CodeAnalysis;
using Arc.Dst.CloudTims.Api.Providers;
using AspNetCore.Authentication.ApiKey;
using Microsoft.Identity.Web;

namespace Arc.Dst.CloudTims.Api.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class AuthenticationExtensions
    {
        #region Public Methods

        /// <summary>
        /// Adds the authentication setup for this api.
        /// </summary>
        /// <param name="services">Collection to add the authentication to.</param>
        /// <param name="configuration">Configuration to get settings for the setup with.</param>
        /// <returns>Collection of services with authentication added.</returns>
        public static IServiceCollection AddApiAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAuthentication(ApiKeyDefaults.AuthenticationScheme)
                .AddApiKeyInHeaderOrQueryParams<ApiKeyProvider>(options =>
                {
                    options.Realm = "Cloud TIMs Api";
                    options.KeyName = "X-API-KEY";
                });
            services.AddAuthentication(Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme)
                .AddMicrosoftIdentityWebApi(configuration.GetSection("AzureAD"));

            return services;
        }

        #endregion
    }
}
