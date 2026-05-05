using Arc.Dst.CloudTims.Api.Services.Base;

namespace Arc.Dst.CloudTims.Api.Services.Models
{
    public class Group: InsertUpdateModelBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this group being active or not.
        /// </summary>
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the code for this group.
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of this group.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        #endregion
    }
}
