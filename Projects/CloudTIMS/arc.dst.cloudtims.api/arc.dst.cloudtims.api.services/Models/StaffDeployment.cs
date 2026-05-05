using Arc.Dst.CloudTims.Api.Services.Base;

namespace Arc.Dst.CloudTims.Api.Services.Models
{
    public class StaffDeployment: InsertUpdateModelBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the status of this staff deployment being active or not.
        /// </summary>
        public bool Active { get; set; }

        /// <summary>
        /// Gets or sets the date that this staff member was deployed.
        /// </summary>
        public DateTime? DeployDate { get; set; }

        /// <summary>
        /// Gets or sets the disaster response this staff member is being deployed to.
        /// </summary>
        public int DisasterResponseId { get; set; }

        /// <summary>
        /// Gets or sets the email address of this user while deployed.
        /// </summary>
        public string? DrEmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the phone number of the staff member while on disaster response.
        /// </summary>        
        public long? DrPhoneNumber { get; set; }

        /// <summary>
        /// Gets or sets the id of the hotel this staff member is staying at while deployed.
        /// </summary>
        public int? HotelId { get; set; }

        /// <summary>
        /// Gets or sets the date that this staff member was last off.
        /// </summary>
        public DateTime? LastDayOff { get; set; }

        /// <summary>
        /// Gets or sets the next day the staff member is to take off.
        /// </summary>
        public DateTime? NextDayOff { get; set; }

        /// <summary>
        /// Gets or sets the date that this staff member out processed from this deployment.
        /// </summary>
        public DateTime? OutProcessedDate { get; set; }

        /// <summary>
        /// Gets or sets the id of the personnel classification for the staff member on this deployment.
        /// </summary>
        public int? PersonnelClassificationId { get; set; }

        /// <summary>
        /// Gets or sets the id of the role this staff member has for the system on this deployment.
        /// </summary>
        public int? RoleId { get; set; }

        /// <summary>
        /// Gets or sets the details of the staff member this deployment is for.
        /// </summary>
        public Staff Staff { get; set; } = new();

        /// <summary>
        /// Gets or sets the id of the staff member this deployment is for.
        /// </summary>
        public int StaffId { get; set; }

        /// <summary>
        /// Gets or sets the category of staff this staff member is on this deployment.
        /// </summary>
        public int? StaffingCategoryId { get; set; }

        /// <summary>
        /// Gets or sets the vehicle that this staff member is currently assigned on this deployment.
        /// </summary>
        public int? VehicleId { get; set; }

        /// <summary>
        /// Gets or sets the id of the location that this staff member is currently working out of on this deployment.
        /// </summary>
        public int? WorkLocationId { get; set; }

        #endregion
    }
}
