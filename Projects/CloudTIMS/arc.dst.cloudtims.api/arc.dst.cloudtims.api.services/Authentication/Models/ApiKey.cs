using System.Security.Claims;
using Arc.Dst.CloudTims.Api.Services.Base;
using AspNetCore.Authentication.ApiKey;

namespace Arc.Dst.CloudTims.Api.Services.Authentication.Models
{
    public class ApiKey : FullModelBase, IApiKey
    {
        #region Properties

        /// <summary>
        /// Gets or sets the unique key for this owner.
        /// </summary>
        public string Key { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the owner of this api key.
        /// </summary>
        public string OwnerName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the claims that provide permissions for this api key owner.
        /// </summary>
        public IReadOnlyCollection<Claim> Claims { get; set; } = new List<Claim>();

        #endregion
    }
}
