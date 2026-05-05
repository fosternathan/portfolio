using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Arc.Dst.CloudTims.Api.Data.Entities.Base;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data.Entities
{
    [Index(nameof(Number), IsUnique = true, Name = "UC_DisasterResponses_Number")]
    public class DisasterResponse: FullEntityBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this disaster response being in use or not.
        /// </summary>
        [Required]
        [DefaultValue(true)]
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the date that the DR will end or did end.
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Gets or sets the name of this disaster response.
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the unique number of this disaster response.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Number { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the date that this disaster response will or did start.
        /// </summary>
        public DateTime? StartDate { get; set; }

        #endregion
    }
}
