using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Arc.Dst.CloudTims.Api.Data.Entities.Base;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data.Entities
{
    [Index(nameof(Code), [nameof(Name)], IsUnique = true, Name = "UC_VehicleColors_CodeName")]
    public class VehicleColor: InsertUpdateEntityBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this vehicle color.
        /// </summary>
        [Required]
        [DefaultValue(true)]
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the code for this vehicle color.
        /// </summary>
        [Required]
        [MaxLength(2)]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of this vehicle color.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        #endregion
    }
}
