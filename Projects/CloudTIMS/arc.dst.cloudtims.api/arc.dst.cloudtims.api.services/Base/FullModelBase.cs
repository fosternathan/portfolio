using System.ComponentModel.DataAnnotations;

namespace Arc.Dst.CloudTims.Api.Services.Base
{
    public abstract class FullModelBase: InsertUpdateModelBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of if this api key is deleted or not.
        /// </summary>
        public bool Deleted { get; set; }

        /// <summary>
        /// Gets or sets the name of the user that deleted this api key.
        /// </summary>
        public string? DeletedBy { get; set; }

        /// <summary>
        /// Gets or sets the date and time of this api key was deleted.
        /// </summary>
        public DateTime? DeletedDate { get; set; }

        #endregion
    }
}
