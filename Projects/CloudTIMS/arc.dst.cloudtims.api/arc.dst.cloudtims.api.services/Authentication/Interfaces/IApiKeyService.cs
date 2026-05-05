using AspNetCore.Authentication.ApiKey;

namespace Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces
{
    public interface IApiKeyService
    {
        #region Methods

        /// <summary>
        /// Validates that the passed api key is valid.
        /// </summary>
        /// <param name="key">Key to validate if is valid or not.</param>
        /// <returns>Api key for the supplied key if valid, otherwise null.</returns>
        Task<IApiKey?> Validate(string key);

        #endregion
    }
}
