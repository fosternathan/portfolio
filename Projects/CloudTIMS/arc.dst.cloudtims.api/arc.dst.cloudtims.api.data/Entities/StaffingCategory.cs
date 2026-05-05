using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Arc.Dst.CloudTims.Api.Data.Entities.Base;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data.Entities
{
    [Index(nameof(Code), IsUnique = true, Name = "UC_StaffingCategories_Name")]
    public class StaffingCategory: InsertUpdateEntityBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this staffing category being available for use or not.
        /// </summary>
        [Required]
        [DefaultValue(true)]
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the unique code for this staffing category.
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name for this staffing category.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        #endregion
    }
}
