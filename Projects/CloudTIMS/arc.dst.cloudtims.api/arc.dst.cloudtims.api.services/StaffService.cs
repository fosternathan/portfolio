using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Base;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Services
{
    public class StaffService(ILogger<StaffService> logger, ICloudTimsUnitOfWork unitOfWork, ISecurityService securityService, IMapper mapper)
        : RepositoryServiceBase(logger, unitOfWork, securityService, mapper), IStaffService
    {
        #region Public Methods

        /// <summary>
        /// Retrieves the staff member with the specified email address.
        /// </summary>
        /// <param name="emailAddress">Email address of the staff member to retrieve with.</param>
        /// <returns>Collection of staff with the specified email address.</returns>
        public async Task<IList<Staff>> GetByEmailAddress(string emailAddress)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(emailAddress, nameof(emailAddress));

            Logger?.LogInformation("Begin getting staff by email address '{emailAddress}'...", emailAddress);

            IList<Staff> staff = [];

            try
            {
                staff = await UnitOfWork.GetRepository<IStaffRepository>().GetByEmailAddress<Staff>(emailAddress);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to retrieve staff member with email address '{emailAddress}'.", emailAddress);
                throw;
            }

            Logger?.LogInformation("Completed getting staff by email address '{emailAddress}' - Count: {count}.", emailAddress, staff?.Count);

            return staff ?? [];
        }

        #endregion
    }
}
