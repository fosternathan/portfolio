using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Arc.Dst.CloudTims.Api.Data.Entities.Base;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data.Entities
{
    [Index(nameof(Name), [nameof(MakeId)], IsUnique = true, Name = "UC_VehicleModels_NameMakeId")]
    public class VehicleModel : InsertUpdateEntityBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this vehicle model being active or not.
        /// </summary>
        [Required]
        [DefaultValue(true)]
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the details of the vehicle make this model is for.
        /// </summary>
        [ForeignKey(nameof(MakeId))]
        public VehicleMake Make { get; set; } = new();

        /// <summary>
        /// Gets or sets the id of the make that this model is for.
        /// </summary>
        [Required]
        public int MakeId { get; set; }

        /// <summary>
        /// Gets or sets the name of this vehicle model.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        #endregion
    }
}
