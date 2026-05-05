using Arc.Dst.CloudTims.Api.Services.Base;

namespace Arc.Dst.CloudTims.Api.Services.Models
{
    public class State: InsertUpdateModelBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the abbreviation of this state.
        /// </summary>
        public string Abbreviation { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the status of this state being active or not.
        /// </summary>
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the name of this state.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        #endregion
    }
}
