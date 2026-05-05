using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Arc.Dst.CloudTims.Api.Data.Entities.Base;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data.Entities
{
    [Index(nameof(Name), [nameof(Code)], IsUnique = true, Name = "UC_Activities_NameCode")]
    public class Activity: InsertUpdateEntityBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this activity being active or not. 
        /// </summary>
        [Required]
        [DefaultValue(true)]
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the unique code for this activity.
        /// </summary>
        [Required]
        [MaxLength(5)]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of this activity.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        #endregion
    }
}
