using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Services.Base
{
    public abstract class RepositoryServiceBase(ILogger logger, ICloudTimsUnitOfWork unitOfWork, ISecurityService securityService, IMapper mapper) 
        : ServiceBase(logger, securityService)
    {
        #region Properties

        /// <summary>
        /// Gets the component for mapping from one type to another.
        /// </summary>
        public IMapper Mapper { get; private set; } = mapper;

        /// <summary>
        /// Gets unit of work for accessing the data source with.
        /// </summary>
        public ICloudTimsUnitOfWork UnitOfWork { get; private set; } = unitOfWork;

        #endregion
    }
}
