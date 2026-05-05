using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Base;
using Arc.Dst.CloudTims.Api.Services.Exceptions;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Services
{
    public class GroupService(ILogger<GroupService> logger, ICloudTimsUnitOfWork unitOfWork, ISecurityService securityService, IMapper mapper)
        : RepositoryServiceBase(logger, unitOfWork, securityService, mapper), IGroupService
    {
        #region Public Methods        

        /// <summary>
        /// Retrieves all the groups in the system.
        /// </summary>
        /// <returns>Collection of groups if any exist, otherwise an empty collection.</returns>
        public async Task<IList<Group>> GetAll()
        {
            Logger?.LogInformation("Begin getting all groups...");

            IList<Group> groups = [];

            try
            {
                groups = await UnitOfWork.GetRepository<IGroupRepository>().GetAll<Group>();
            } 
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get all groups.");
                throw;
            }

            Logger?.LogInformation("Completed getting all groups - found: {groupsCount}.", groups.Count);

            return groups;
        }

        /// <summary>
        /// Retrieves the group with the specified group id.
        /// </summary>
        /// <param name="code">Code to get the group with.</param>
        /// <returns>Group if one exists for the code, otherwise null.</returns>
        public async Task<Group?> GetByCode(string code)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(code, nameof(code));

            Logger?.LogInformation("Begin getting group with code '{code}'...", code);

            Group? group = null;

            try
            {
                group = await UnitOfWork.GetRepository<IGroupRepository>().GetByCode<Group>(code);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get group with code '{code}'.", code);
                throw;
            }

            Logger?.LogInformation("Completed getting group with code '{code}' - found: {foundStatus}.", code, group != null);

            return group;
        }

        /// <summary>
        /// Saves the passed group.
        /// </summary>
        /// <param name="groupToSave">Group details to be saved.</param>
        public async Task Save(Group groupToSave)
        {
            ArgumentNullException.ThrowIfNull(groupToSave, nameof(groupToSave));
            ExistsAlreadyException.ThrowIfExists(() => CheckIfCodeExists(groupToSave.Code), nameof(Group), 
                new Dictionary<string, string> { { nameof(Group.Code), groupToSave.Code } });

            Logger?.LogInformation("Begin saving group with id '{id}'...", groupToSave.Id);

            try
            {
                await UnitOfWork.GetRepository<IGroupRepository>().Save(Mapper.Map<Data.Entities.Group>(groupToSave));
                await UnitOfWork.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save group with id '{id}'.", groupToSave.Id);
                throw;
            }

            Logger?.LogInformation("Completed saving group with id '{id}'.", groupToSave.Id);
        }

        #endregion

        #region Private Methods

        private async Task<bool> CheckIfCodeExists(string code)
        {
            Group? group = await GetByCode(code);

            return group != null;
        }

        #endregion
    }
}
