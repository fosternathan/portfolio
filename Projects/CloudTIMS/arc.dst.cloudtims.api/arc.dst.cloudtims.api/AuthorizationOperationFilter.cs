using System.Diagnostics.CodeAnalysis;
using AspNetCore.Authentication.ApiKey;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Arc.Dst.CloudTims.Api
{
    [ExcludeFromCodeCoverage]
    public class AuthorizationOperationFilter : IOperationFilter
    {
        #region Public Methods

        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            operation.Parameters ??= new List<OpenApiParameter>();

            operation.Parameters.Add(new()
            {
                Name = "X-Correlation-Id",               
                In = ParameterLocation.Header,
                Required = true
            });

            // Get Authorize attribute
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            var attributes = context.MethodInfo.DeclaringType.GetCustomAttributes(true)
                                    .Union(context.MethodInfo.GetCustomAttributes(true))
                                    .OfType<AuthorizeAttribute>();
#pragma warning restore CS8602 // Dereference of a possibly null reference.

            if (attributes != null && attributes.Any())
            {
                var attr = attributes.ToList()[0];

                // Add what should be show inside the security section
                IList<string> securityInfos = new List<string>
                {
                    $"{nameof(AuthorizeAttribute.Policy)}:{attr.Policy}",
                    $"{nameof(AuthorizeAttribute.Roles)}:{attr.Roles}",
                    $"{nameof(AuthorizeAttribute.AuthenticationSchemes)}:{attr.AuthenticationSchemes}"
                };

                switch (attr.AuthenticationSchemes)
                {
                    case var p when p == ApiKeyDefaults.AuthenticationScheme:
                        operation.Security = new List<OpenApiSecurityRequirement>()
                   {
                        new()
                        {
                            {
                                new OpenApiSecurityScheme
                                {
                                    Reference = new OpenApiReference
                                    {
                                        Id = "ApiKey", // Must fit the defined Id of SecurityDefinition in global configuration
                                        Type = ReferenceType.SecurityScheme,
                                    }
                                },
                                securityInfos
                            }
                        }
                    };
                        break;

                    case var p when p == JwtBearerDefaults.AuthenticationScheme:
                    default:
                        operation.Security = new List<OpenApiSecurityRequirement>()
                    {
                        new()
                        {
                            {
                                new OpenApiSecurityScheme
                                {
                                    Reference = new OpenApiReference
                                    {
                                        Id = "OAuth2", // Must fit the defined Id of SecurityDefinition in global configuration
                                        Type = ReferenceType.SecurityScheme
                                    }
                                },
                                securityInfos
                            }
                        }
                    };
                        break;
                }
            }
            else
            {
                operation.Security.Clear();
            }
        }

        #endregion
    }
}
