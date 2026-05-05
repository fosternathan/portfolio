using Arc.Dst.CloudTims.Api.Services.Base;

namespace Arc.Dst.CloudTims.Api.Services.Models
{
    public class DocumentType: InsertUpdateModelBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this document type being in use or not.
        /// </summary>
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the description of this document type.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the name of this document type.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        #endregion
    }
}
