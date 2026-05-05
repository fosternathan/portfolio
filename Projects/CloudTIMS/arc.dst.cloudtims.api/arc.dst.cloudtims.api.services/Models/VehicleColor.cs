using Arc.Dst.CloudTims.Api.Services.Base;

namespace Arc.Dst.CloudTims.Api.Services.Models
{
    public class VehicleColor: InsertUpdateModelBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this vehicle color.
        /// </summary>
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the code for this vehicle color.
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of this vehicle color.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        #endregion
    }
}
