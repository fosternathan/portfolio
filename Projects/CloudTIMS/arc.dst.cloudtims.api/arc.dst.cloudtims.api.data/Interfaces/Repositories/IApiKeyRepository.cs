using Arc.Dst.CloudTims.Api.Data.Entities;
using Common.Data.GenericRepository.Abstractions;

namespace Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories
{
    public interface IApiKeyRepository: IRepository<ApiKey>
    {
        #region Methods

        /// <summary>
        /// Retrieves the api key entry for the passed key.
        /// </summary>
        /// <typeparam name="TReturnType">Type that the results should be returned as.</typeparam>
        /// <param name="key">Unique key to get the api key with.</param>
        /// <returns>Api Key if any exist for the key, otherwise null.</returns>
        Task<TReturnType?> GetActiveByKey<TReturnType>(string key);

        #endregion
    }
}
