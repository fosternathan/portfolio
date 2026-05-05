using Arc.Dst.CloudTims.Api.Data.Entities;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using AutoMapper;
using Common.Data.GenericRepository;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Data.Repositories
{
    public class ApiKeyRepository(ILogger<ApiKeyRepository> logger, IDataContext dataContext, IMapper mapper) 
        : GenericRepository<ApiKey>(dataContext, logger, mapper), IApiKeyRepository
    {
        #region Public Methods

        /// <summary>
        /// Retrieves the api key entry for the passed key.
        /// </summary>
        /// <typeparam name="TReturnType">Type that the results should be returned as.</typeparam>
        /// <param name="key">Unique key to get the api key with.</param>
        /// <returns>Api Key if any exist for the key, otherwise null.</returns>
        public async Task<TReturnType?> GetActiveByKey<TReturnType>(string key)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(key, nameof(key));

            Logger?.LogInformation("Begin getting api key by key...");

            TReturnType? result = default;

            try
            {
                result = await GetOneAsync<TReturnType>(e => e.Key.Equals(key) && e.Active == true && e.Deleted == false);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get api key using key.");
                throw;
            }

            Logger?.LogInformation("Completed getting api key by key.");

            return result;
        }

        #endregion
    }
}
