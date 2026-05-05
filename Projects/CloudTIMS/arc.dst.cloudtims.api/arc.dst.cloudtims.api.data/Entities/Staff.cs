using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Arc.Dst.CloudTims.Api.Data.Entities.Base;

namespace Arc.Dst.CloudTims.Api.Data.Entities
{
    public class Staff: FullEntityBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this staff member being in use or not.
        /// </summary>
        [Required]
        [DefaultValue(true)]
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the deployments that this staff member have been on.
        /// </summary>
        public IList<StaffDeployment> Deployments { get; set; } = new List<StaffDeployment>();

        /// <summary>
        /// Gets or sets the email address of this staff member.
        /// </summary>
        [MaxLength(255)]
        public string? EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the first name of this staff member.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the initials of this staff member.
        /// </summary>
        [Required]
        [MaxLength(3)]
        public string Initials { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the last name of this staff member.
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the unique member number assigned to this staff member.
        /// </summary>
        [MaxLength(50)]
        public string? MemberNumber { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the unique id that specifies the personnel classification for this staff member.
        /// </summary>        
        [MaxLength(100)]        
        public string? PreferredName { get; set; }

        /// <summary>
        /// Gets or sets the role this staff member has to access the system.
        /// </summary>
        public int? RoleId { get; set; }

        /// <summary>
        /// Gets or sets the phone number of this staff member as it is in volunteer connection.
        /// </summary>        
        public long? VCPhoneNumber { get; set; }

        #endregion
    }
}
