using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arc.Dst.CloudTims.Api.Services.Base
{
    public abstract class InsertUpdateModelBase: ModelBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the name of the user that created this api key.
        /// </summary>
        public string CreatedBy { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the date and time that this api key was initially created.
        /// </summary>
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Get or sets the name of the user that last modified this api key.
        /// </summary>
        public string? ModifiedBy { get; set; }

        /// <summary>
        /// Gets or sets the date and time that this api key was last modified.
        /// </summary>
        public DateTime? ModifiedDate { get; set; }

        #endregion
    }
}
