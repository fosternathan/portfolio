using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Arc.Dst.CloudTims.Api.Data.Entities.Base;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Arc.Dst.CloudTims.Api.Data.Entities
{
    [Index(nameof(ActivityId), [nameof(GroupId), nameof(PositionId)], IsUnique = true, Name = "UC_Gaps_ActivityIdGroupIdPositionId")]
    public class Gap: FullEntityBase, IAuditableEntity
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this GAP being active or not.
        /// </summary>
        [DefaultValue(true)]
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the details of the activity for this GAP.
        /// </summary>
        [ForeignKey(nameof(ActivityId))]
        public Activity? Activity { get; set; }

        /// <summary>
        /// Gets or sets the id of the activity of this GAP.
        /// </summary>
        public int? ActivityId { get; set; }

        /// <summary>
        /// Gets or sets the details of the group for this GAP.
        /// </summary>
        [ForeignKey(nameof(GroupId))]
        public Group Group { get; set; } = new();

        /// <summary>
        /// Gets or sets the id of the group of this GAP.
        /// </summary>
        [Required]
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the details of the position for this GAP.
        /// </summary>
        [ForeignKey(nameof(PositionId))]
        public Position Position { get; set; } = new();

        /// <summary>
        /// Gets or sets the id of the position of this GAP.
        /// </summary>
        [Required]
        public int PositionId { get; set; }

        #endregion
    }
}
