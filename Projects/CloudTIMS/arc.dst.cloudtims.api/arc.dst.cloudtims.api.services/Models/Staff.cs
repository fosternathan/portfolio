using Arc.Dst.CloudTims.Api.Services.Base;

namespace Arc.Dst.CloudTims.Api.Services.Models
{
    public class Staff: FullModelBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this staff member being in use or not.
        /// </summary>
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the deployment that the staff member is currently on.
        /// </summary>
        public StaffDeployment? ActiveDeployment { 
            get
            {
                if(Deployments?.Count > 0)
                {
                    return Deployments.FirstOrDefault(
                        f => f.Active == true &&
                        f.DeployDate != null && 
                        f.DeployDate <= DateTime.Now &&
                        (f.OutProcessedDate == null || f.OutProcessedDate >= DateTime.Now.Date)
                    );
                }

                return null;
            }
        }

        /// <summary>
        /// Gets or sets the deployments this staff member has been on or is on currently.
        /// </summary>
        public IList<StaffDeployment> Deployments { get; set; } = new List<StaffDeployment>();

        /// <summary>
        /// Gets or sets the email address of this staff member.
        /// </summary>
        public string? EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the first name of this staff member.
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the initials of this staff member.
        /// </summary>
        public string Initials { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the last name of this staff member.
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the unique member number assigned to this staff member.
        /// </summary>
        public string? MemberNumber { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the unique id that specifies the personnel classification for this staff member.
        /// </summary>   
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
