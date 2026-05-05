using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Authentication.Models;
using Arc.Dst.CloudTims.Api.Services.Base;
using AspNetCore.Authentication.ApiKey;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Services
{
    public class ApiKeyService(ILogger<ApiKeyService> logger, ICloudTimsUnitOfWork unitOfWork, ISecurityService securityService, IMapper mapper) 
        : RepositoryServiceBase(logger, unitOfWork, securityService, mapper), IApiKeyService
    {
        #region Public Methods

        /// <summary>
        /// Validates if the passed key is a valid api key or not.
        /// </summary>
        /// <param name="key">Value to check if is a valid api key or not.</param>
        /// <returns>ApiKey that was found if exists, otherwise null.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the key is null, empty or whitespace.</exception>
        public async Task<IApiKey?> Validate(string key)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(key, nameof(key));

            Logger.LogInformation("Begin validating api key by key...");

            IApiKey? apiKey = null;

            try
            {
                ApiKey? result = await UnitOfWork.GetRepository<IApiKeyRepository>().GetActiveByKey<ApiKey>(key);

                if(result != null)
                {
                    apiKey = new ApiKey()
                    {
                        OwnerName = result.OwnerName,
                        Key = result.Key
                    };
                }
            }
            catch(Exception ex)
            {
                Logger.LogError(ex, "Unable to validate api key.");
                throw;
            }

            Logger.LogInformation("Completed validating api key by key.");

            return apiKey;
        }

        #endregion
    }
}
