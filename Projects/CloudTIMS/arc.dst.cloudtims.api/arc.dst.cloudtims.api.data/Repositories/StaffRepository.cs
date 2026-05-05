using Arc.Dst.CloudTims.Api.Data.Entities;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using AutoMapper;
using Common.Data.GenericRepository;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Data.Repositories
{
    public class StaffRepository(IDataContext dataContext, ILogger<StaffRepository> logger, IMapper mapper)
        : GenericRepository<Staff>(dataContext, logger, mapper), IStaffRepository
    {
        #region Public Methods

        /// <summary>
        /// Retrieves a staff member by their email address.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the staff results back as.</typeparam>
        /// <param name="emailAddress">Email address of the staff member to get staff with.</param>
        /// <returns>Staff members that have the specified email address, or empty collection if none exist.</returns>
        public async Task<IList<ReturnType>> GetByEmailAddress<ReturnType>(string emailAddress)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(emailAddress, nameof(emailAddress));

            Logger?.LogInformation("Begin getting staff member with email address '{emailAddress}'...", emailAddress);

            IList<ReturnType>? staff = default;

            staff = await GetAsync<ReturnType>(s => ((s.EmailAddress != null && s.EmailAddress == emailAddress) || 
            (s.Deployments.Any(c => c.DrEmailAddress != null && c.DrEmailAddress == emailAddress))) && 
            s.Active == true);

            Logger?.LogInformation("Completed getting staff member with email address '{emailAddress}' - found {foundStatus}.", emailAddress, staff != null);

            return staff ?? [];
        }

        #endregion
    }
}
