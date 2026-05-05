using Arc.Dst.CloudTims.Api.Services.Base;

namespace Arc.Dst.CloudTims.Api.Services.Models
{
    public class Activity: InsertUpdateModelBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this activity being active or not. 
        /// </summary>
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the unique code for this activity.
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of this activity.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        #endregion
    }
}
