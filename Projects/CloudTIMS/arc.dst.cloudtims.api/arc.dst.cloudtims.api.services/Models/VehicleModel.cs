using Arc.Dst.CloudTims.Api.Services.Base;

namespace Arc.Dst.CloudTims.Api.Services.Models
{
    public class VehicleModel: InsertUpdateModelBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this vehicle model being active or not.
        /// </summary>
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the details of the vehicle make this model is for.
        /// </summary>
        public VehicleMake Make { get; set; } = new();

        /// <summary>
        /// Gets or sets the id of the make that this model is for.
        /// </summary>
        public int MakeId { get; set; }

        /// <summary>
        /// Gets or sets the name of this vehicle model.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        #endregion
    }
}
