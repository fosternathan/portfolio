using System.Diagnostics.CodeAnalysis;
using Microsoft.OpenApi.Models;

namespace Arc.Dst.CloudTims.Api.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class SwaggerExtensions
    {
        #region Public Methods

        /// <summary>
        /// Adds the swagger service setup to the services.
        /// </summary>
        /// <param name="services">Collection of services to register swagger with.</param>
        /// <returns>Services with the swagger registered.</returns>
        public static IServiceCollection AddSwagger(this IServiceCollection services)
        {
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(config =>
            {
                config.SwaggerDoc("v1", new OpenApiInfo { Title = "CloudTIMs API", Version = "v1" });

                config.OperationFilter<AuthorizationOperationFilter>();

                config.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
                {
                    Name = "X-API-KEY",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Description = "Authorization by X-API-KEY inside request's header",
                    Scheme = "ApiKeyScheme"
                });

                config.AddSecurityDefinition("OAuth2", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });
            });

            return services;
        }

        /// <summary>
        /// Sets up the app to use swagger.
        /// </summary>
        /// <param name="builder">Application builder to setup swagger with.</param>
        public static void UseSwaggerAndUI(this IApplicationBuilder builder)
        {
            builder.UseSwagger();
            builder.UseSwaggerUI();
        }

        #endregion
    }
}
