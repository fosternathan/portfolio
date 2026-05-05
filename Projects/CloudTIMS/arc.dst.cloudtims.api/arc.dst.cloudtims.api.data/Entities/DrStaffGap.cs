using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Arc.Dst.CloudTims.Api.Data.Entities.Base;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data.Entities
{
    [Index(nameof(StaffDeploymentId), [nameof(GapId)], IsUnique = true, Name = "UC_DrGaps_StaffDeploymentIdGapId")]
    public class DrStaffGap: InsertUpdateEntityBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this staff gap being active or not.
        /// </summary>
        [Required]
        [DefaultValue(true)]
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the id of the gap this staff member has been deployed as.
        /// </summary>
        [Required]
        public int GapId { get; set; }

        /// <summary>
        /// Gets or sets the id of the deployment for the staff member this GAP is for.
        /// </summary>
        [Required]
        public int StaffDeploymentId { get; set; }

        #endregion
    }
}
