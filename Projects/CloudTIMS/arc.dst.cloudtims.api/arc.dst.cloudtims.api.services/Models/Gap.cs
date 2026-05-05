using Arc.Dst.CloudTims.Api.Services.Base;

namespace Arc.Dst.CloudTims.Api.Services.Models
{
    public class Gap: FullModelBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this GAP being active or not.
        /// </summary>
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the details of the activity for this GAP.
        /// </summary>
        public Activity? Activity { get; set; }

        /// <summary>
        /// Gets or sets the id of the activity of this GAP.
        /// </summary>
        public int? ActivityId { get; set; }

        /// <summary>
        /// Gets or sets the details of the group for this GAP.
        /// </summary>
        public Group Group { get; set; } = new();

        /// <summary>
        /// Gets or sets the id of the group of this GAP.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the details of the position for this GAP.
        /// </summary>
        public Position Position { get; set; } = new();

        /// <summary>
        /// Gets or sets the id of the position of this GAP.
        /// </summary>
        public int PositionId { get; set; }

        #endregion
    }
}
