using Arc.Dst.CloudTims.Api.Services.Authentication.Models;
using Microsoft.AspNetCore.Http;

namespace Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces
{
    public interface ISecurityService
    {
        #region Properties

        /// <summary>
        /// Gets the details of the current logged in user.
        /// </summary>
        User? LoggedInUser { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Retrieves the user that is currently logged in.
        /// </summary>
        /// <returns>User if one exists for the email address and they are currently deployed and/or an LFC user.</returns>
        Task<User?> GetLoggedInUser();

        #endregion
    }
}
