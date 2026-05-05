using Arc.Dst.CloudTims.Api.Services.Base;

namespace Arc.Dst.CloudTims.Api.Services.Models
{
    public class ApiKey: InsertUpdateModelBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this api key being active or not.
        /// </summary>
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the key for this api key.
        /// </summary>
        public string Key { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the owner of this api key.
        /// </summary>
        public string OwnerName { get; set; } = string.Empty;

        #endregion
    }
}
