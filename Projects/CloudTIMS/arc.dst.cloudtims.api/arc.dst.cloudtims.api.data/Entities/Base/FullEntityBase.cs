using System.ComponentModel.DataAnnotations;
using Common.Data.GenericRepository.Abstractions;

namespace Arc.Dst.CloudTims.Api.Data.Entities.Base
{
    public abstract class FullEntityBase: InsertUpdateEntityBase, ISoftDeleteEntity
    {
        #region Properties

        #region ISoftDeletEntity Members

        /// <summary>
        /// Gets or sets the status of if this api key is deleted or not.
        /// </summary>
        public bool Deleted { get; set; }

        /// <summary>
        /// Gets or sets the name of the user that deleted this api key.
        /// </summary>
        [MaxLength(50)]
        public string? DeletedBy { get; set; }

        /// <summary>
        /// Gets or sets the date and time of this api key was deleted.
        /// </summary>
        public DateTime? DeletedDate { get; set; }

        #endregion

        #endregion
    }
}
