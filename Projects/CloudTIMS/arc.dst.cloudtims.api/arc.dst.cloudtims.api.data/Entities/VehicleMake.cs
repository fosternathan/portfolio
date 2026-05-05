using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Arc.Dst.CloudTims.Api.Data.Entities.Base;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data.Entities
{
    [Index(nameof(Name), IsUnique = true, Name = "UC_VehicleMakes_Name")]
    public class VehicleMake: InsertUpdateEntityBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this vehicle make being active or not.
        /// </summary>
        [Required]
        [DefaultValue(true)]
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the name of this vehicle make.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        #endregion
    }
}
