using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Authentication.Models;
using Arc.Dst.CloudTims.Api.Services.Models;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Services.Authentication
{
    public class SecurityService(ILogger<SecurityService> logger, IHttpContextAccessor httpContextAccessor, IMapper mapper, IStaffRepository staffRepository) : ISecurityService
    {
        #region Private Member Variables

        private User? _loggedInUser;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the user name of the currently logged in user.
        /// </summary>
        public string? LoggedInUserName
        {
            get
            {
                return httpContextAccessor.HttpContext?.User?.Claims?.FirstOrDefault(c => c.Type.Equals("preferred_username"))?.Value ?? string.Empty;
            }
        }

        /// <summary>
        /// Gets the details of the current logged in user.
        /// </summary>
        public User? LoggedInUser
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(LoggedInUserName) && (_loggedInUser == null || !_loggedInUser.EmailAddress.Equals(LoggedInUserName)))
                {
                    _loggedInUser = GetLoggedInUser().Result;
                }

                return _loggedInUser;
            }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Retrieves the user that is currently logged in.
        /// </summary>
        /// <returns>User if one exists for the email address and they are currently deployed and/or an LFC user.</returns>
        public async Task<User?> GetLoggedInUser()
        {
            logger?.LogInformation("Begin getting logged in user...");

            User? loggedInUser = null;

            try
            {
                if (!string.IsNullOrWhiteSpace(LoggedInUserName))
                {
                    IList<Staff> staff = await staffRepository.GetByEmailAddress<Staff>(LoggedInUserName);

                    if (staff?.Count > 0)
                    {
                        loggedInUser = mapper.Map<User>(staff.FirstOrDefault(f => (f.RoleId.HasValue || (f.ActiveDeployment != null && f.ActiveDeployment.RoleId.HasValue))));
                    }
                }
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "Unable to retrieve logged in user.");
            }

            logger?.LogInformation("Completed getting logged in user.");

            return loggedInUser;
        }

        #endregion
    }
}
