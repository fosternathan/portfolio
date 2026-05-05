using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Arc.Dst.CloudTims.Api.Data.Entities.Base;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data.Entities
{
    [Index(nameof(Key), IsUnique = true, Name = "UC_ApiKeys_Name")]
    public class ApiKey : FullEntityBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this api key being active or not.
        /// </summary>
        [Required]
        [DefaultValue(true)]
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the key for this api key.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Key { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the name of the owner of this api key.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string OwnerName { get; set; } = string.Empty;

        #endregion
    }
}
