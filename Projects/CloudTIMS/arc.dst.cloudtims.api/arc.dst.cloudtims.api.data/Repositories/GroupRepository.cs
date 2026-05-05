using Arc.Dst.CloudTims.Api.Data.Entities;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using AutoMapper;
using Common.Data.GenericRepository;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Data.Repositories
{
    public class GroupRepository(IDataContext dataContext, ILogger<GroupRepository> logger, IMapper mapper)
        : GenericRepository<Group>(dataContext, logger, mapper), IGroupRepository
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all the groups from the data source.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <returns>Collection of groups if any exist, otherwise an empty collection.</returns>
        public async Task<IList<ReturnType>> GetAll<ReturnType>()
        {
            Logger?.LogInformation("Begin getting all groups...");

            IList<ReturnType> groups = [];

            try
            {
                groups = await GetAsync<ReturnType>();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get all groups.");
                throw;
            }

            Logger?.LogInformation("Completed getting all groups - found: {groupCount}.", groups.Count);

            return groups;
        }

        /// <summary>
        /// Retrieves the group with the specified code.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="code">Code to get the group with.</param>
        /// <returns>Group if one exists for the code, otherwise null.</returns>
        public async Task<ReturnType?> GetByCode<ReturnType>(string code)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(code, nameof(code));

            Logger?.LogInformation("Begin getting group for code '{code}'...", code);

            ReturnType? group = default;

            try
            {
                group = await GetOneAsync<ReturnType>(g => g.Code.Equals(code));
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get group for code '{code}'.", code);
                throw;
            }

            Logger?.LogInformation("Completed getting group for code '{code}' - found: {foundStatus}.", code, group != null);

            return group;
        }

        /// <summary>
        /// Saves the passed group.
        /// </summary>
        /// <param name="groupToSave">Group to be saved.</param>
        public async Task Save(Group groupToSave)
        {
            ArgumentNullException.ThrowIfNull(groupToSave, nameof(groupToSave));

            Logger?.LogInformation("Begin saving group with id '{id}'...", groupToSave.Id);

            try
            {
                if (groupToSave.Id <= 0)
                {
                    await InsertAsync(groupToSave);
                }
                else
                {
                    await UpdateAsync(groupToSave);
                }
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save group with id '{id}'.", groupToSave.Id);
                throw;
            }

            Logger?.LogInformation("Completed saving group with id '{id}'.", groupToSave.Id);
        }

        #endregion
    }
}
