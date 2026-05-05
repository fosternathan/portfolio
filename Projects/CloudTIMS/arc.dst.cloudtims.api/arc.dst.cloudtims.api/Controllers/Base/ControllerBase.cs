using Microsoft.AspNetCore.Mvc;

namespace Arc.Dst.CloudTims.Api.Controllers.Base
{
    public abstract class BaseController<ServiceType>(ILogger logger, ServiceType service): ControllerBase()
    {
        #region Properties

        /// <summary>
        /// Gets the logger for recording message or error.
        /// </summary>
        public ILogger? Logger { get; } = logger;

        /// <summary>
        /// Gets the service for the controller.
        /// </summary>
        public ServiceType Service { get; } = service;

        #endregion
    }
}
