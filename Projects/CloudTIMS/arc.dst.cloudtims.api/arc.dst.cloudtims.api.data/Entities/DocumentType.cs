using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Arc.Dst.CloudTims.Api.Data.Entities.Base;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data.Entities
{
    [Index(nameof(Name), IsUnique = true, Name = "UC_DocumentTypes_Name")]
    public class DocumentType: InsertUpdateEntityBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this document type being in use or not.
        /// </summary>
        [Required]
        [DefaultValue(true)]
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the description of this document type.
        /// </summary>
        [MaxLength(255)]
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the name of this document type.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        #endregion
    }
}
