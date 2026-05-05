using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Arc.Dst.CloudTims.Api.Data.Entities.Base;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data.Entities
{
    [Index(nameof(Name), [nameof(Abbreviation)], IsUnique = true, Name = "UC_States_NameAbbreviation")]
    public class State: InsertUpdateEntityBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the abbreviation of this state.
        /// </summary>
        [Required]
        [MaxLength(2)]
        public string Abbreviation { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the status of this state being active or not.
        /// </summary>
        [Required]
        [DefaultValue(true)]
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the name of this state.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        #endregion
    }
}
