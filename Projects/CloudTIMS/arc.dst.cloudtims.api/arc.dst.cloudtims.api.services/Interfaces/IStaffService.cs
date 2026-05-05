using Arc.Dst.CloudTims.Api.Services.Models;

namespace Arc.Dst.CloudTims.Api.Services.Interfaces
{
    public interface IStaffService
    {
        #region Methods

        /// <summary>
        /// Retrieves the staff member with the specified email address.
        /// </summary>
        /// <param name="emailAddress">Email address of the staff member to retrieve with.</param>
        /// <returns>Collection of staff with the specified email address.</returns>
        Task<IList<Staff>> GetByEmailAddress(string emailAddress);

        #endregion
    }
}
