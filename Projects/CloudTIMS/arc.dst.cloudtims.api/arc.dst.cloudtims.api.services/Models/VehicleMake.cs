using Arc.Dst.CloudTims.Api.Services.Base;

namespace Arc.Dst.CloudTims.Api.Services.Models
{
    public class VehicleMake: InsertUpdateModelBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this vehicle make being active or not.
        /// </summary>
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the name of this vehicle make.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        #endregion
    }
}
