using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Arc.Dst.CloudTims.Api.Data.Entities.Base;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data.Entities
{
    [Index(nameof(Code), IsUnique = true, Name = "UC_Groups_Code")]
    public class Group: InsertUpdateEntityBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this group being active or not.
        /// </summary>
        [Required]
        [DefaultValue(true)]
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the code for this group.
        /// </summary>
        [Required]
        [MaxLength(5)]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of this group.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        #endregion
    }
}
