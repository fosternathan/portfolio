using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Authentication.Models;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Services.Base
{
    public abstract class ServiceBase(ILogger logger, ISecurityService securityService)
    {
        #region Properties        

        /// <summary>
        /// Gets the details of the current logged in user.
        /// </summary>
        public User? LoggedInUser
        {
            get
            {
                return securityService.LoggedInUser;
            }
        }

        /// <summary>
        /// Gets or sets the component for recording messages and errors with.
        /// </summary>
        public ILogger Logger { get; private set; } = logger;

        #endregion
    }
}
