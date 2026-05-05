using System.Diagnostics.CodeAnalysis;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using AspNetCore.Authentication.ApiKey;

namespace Arc.Dst.CloudTims.Api.Providers
{
    [ExcludeFromCodeCoverage]
    public class ApiKeyProvider: IApiKeyProvider
    {
        #region Private Member Variables

        private readonly ILogger<ApiKeyProvider> _logger;
        private readonly IApiKeyService _apiKeyService;

        #endregion

        #region Constructors

        /// <summary>
        /// Constructor that accepts the injected components.
        /// </summary>
        /// <param name="logger">Component for recording messages and errors.</param>
        /// <param name="apiKeyService">Component for working with api keys.</param>
        public ApiKeyProvider(ILogger<ApiKeyProvider> logger, IApiKeyService apiKeyService)
        {
            _logger = logger;
            _apiKeyService = apiKeyService;
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Provides the validation of the passed api key.
        /// </summary>
        /// <param name="key">Key to validate if is valid or not.</param>
        /// <returns>Api key if it is valid, otherwise null.</returns>
        public async Task<IApiKey?> ProvideAsync(string key)
        {
            try
            {
                return await _apiKeyService.Validate(key);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Unable to authenticate api key.");
                throw;
            }
        }

        #endregion
    }
}
