using System.ComponentModel.DataAnnotations;
using Common.Data.GenericRepository.Abstractions;

namespace Arc.Dst.CloudTims.Api.Data.Entities.Base
{
    public abstract class InsertUpdateEntityBase: EntityBase, IInsertableEntity, IUpdateableEntity
    {
        #region Properties

        #region IInsertableEntity Members

        /// <summary>
        /// Gets or sets the name of the user that created this api key.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string CreatedBy { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the date and time that this api key was initially created.
        /// </summary>
        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        #endregion

        #region IUpdateableEntity Members

        /// <summary>
        /// Get or sets the name of the user that last modified this api key.
        /// </summary>
        [MaxLength(50)]
        public string? ModifiedBy { get; set; }

        /// <summary>
        /// Gets or sets the date and time that this api key was last modified.
        /// </summary>
        public DateTime? ModifiedDate { get; set; }

        #endregion

        #endregion
    }
}
