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
    public class GapService(ILogger<GapService> logger, ICloudTimsUnitOfWork unitOfWork, ISecurityService securityService, IMapper mapper)
        :RepositoryServiceBase(logger, unitOfWork, securityService, mapper), IGapService
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all the GAPs from the system.
        /// </summary>
        /// <returns>Collection of GAPs if any exist, otherwise an empty collection.</returns>
        public async Task<IList<Gap>> GetAll()
        {
            Logger?.LogInformation("Begin getting all Gaps...");

            IList<Gap> gaps = [];

            try
            {
                gaps = await UnitOfWork.GetRepository<IGapRepository>().GetAll<Gap>();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get all Gaps.");
                throw;
            }

            Logger?.LogInformation("Completed getting all Gaps - found: {gapsCount}.", gaps.Count);

            return gaps;
        }

        /// <summary>
        /// Retrieves the GAPs that have the specified group id.
        /// </summary>
        /// <param name="groupId">Identifier of the group to get GAPs for.</param>
        /// <returns>Collection of GAPs if any have the group id, otherwise an empty collection.</returns>
        public async Task<IList<Gap>> GetByGroup(int groupId)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(groupId, 1, nameof(groupId));

            Logger?.LogInformation("Begin getting gaps with group id '{groupId}'...", groupId);

            IList<Gap> gaps = [];

            try
            {
                gaps = await UnitOfWork.GetRepository<IGapRepository>().GetByGroup<Gap>(groupId);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get gaps with group id '{groupId}'.", groupId);
                throw;
            }

            Logger?.LogInformation("Compelted getting gaps with group id '{groupId}' - found: {gapsCount}.", groupId, gaps.Count);

            return gaps;
        }

        /// <summary>
        /// Retrieves the GAP with the specified group, activity and position.
        /// </summary>
        /// <param name="groupId">Identifier of the group to get.</param>
        /// <param name="activityId">Identifier of the activity to get.</param>
        /// <param name="positionId">Identifier of the position to get.</param>
        /// <returns>Gap if any exist for the specified criteria, otherwise null.</returns>
        public async Task<Gap?> GetByGroupActivityAndPosition(int groupId, int? activityId, int positionId)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(groupId, 1, nameof(groupId));
            if(activityId != null)
            {
                ArgumentOutOfRangeException.ThrowIfLessThan(activityId.Value, 1, nameof(groupId));
            }
            ArgumentOutOfRangeException.ThrowIfLessThan(positionId, 1, nameof(positionId));

            Logger?.LogInformation("Begin getting Gap with group id '{groupId}', activity id '{activityId}' and position id '{positionId}'...", groupId,
                activityId ?? -1, positionId);

            Gap? gap = null;

            try
            {
                gap = await UnitOfWork.GetRepository<IGapRepository>().GetByGroupActivityAndPosition<Gap>(groupId, activityId, positionId);
                await UnitOfWork.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get Gap with group id '{groupId}', activity id '{activityId}' and position id '{positionId}'.", groupId,
                    activityId ?? -1, positionId);
                throw;
            }

            Logger?.LogInformation("Completed getting Gap with group id '{groupId}', activity id '{activityId}' and position id '{positionId}' - found: {foundStatus}.",
                groupId, activityId ?? -1, positionId, gap != null);

            return gap;
        }

        /// <summary>
        /// Retrieves the GAPs that have the specified group and activity ids.
        /// </summary>
        /// <param name="groupId">Identifier of the group to get.</param>
        /// <param name="activityId">Identifier of the activity to get.</param>
        /// <returns>Collection of GAPs if any have the group and activity ids, otherwise an empty collection.</returns>
        public async Task<IList<Gap>> GetByGroupAndActivity(int groupId, int? activityId)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(groupId, 1, nameof(groupId));
            if(activityId != null)
            {
                ArgumentOutOfRangeException.ThrowIfLessThan(activityId.Value, 1, nameof(activityId));
            }

            Logger?.LogInformation("Begin getting gaps by group id '{groupId}' and activity id '{activityId}'...", groupId, activityId ?? -1);

            IList<Gap> gaps = [];

            try
            {
                gaps = await UnitOfWork.GetRepository<IGapRepository>().GetByGroupAndActivity<Gap>(groupId, activityId) ?? [];
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get gaps with group id '{groupId}' and activity id '{activityId}'.", groupId, activityId ?? -1);
                throw;
            }

            Logger?.LogInformation("Completed geting gaps by group id '{groupId}' and activity id '{activityId}' - found: {foundCount}.", groupId,
                activityId ?? -1, gaps.Count);

            return gaps;
        }

        /// <summary>
        /// Saves the passed gap.
        /// </summary>
        /// <param name="gapToSave">Details to be saved.</param>
        public async Task Save(Gap gapToSave)
        {
            ArgumentNullException.ThrowIfNull(gapToSave, nameof(gapToSave));
            ExistsAlreadyException.ThrowIfExists(() => CheckIfExists(gapToSave.GroupId, gapToSave.ActivityId, gapToSave.PositionId), nameof(Gap),
                new Dictionary<string, string> {
                    { nameof(Gap.GroupId), gapToSave.GroupId.ToString() },
                    { nameof(Gap.ActivityId), gapToSave.ActivityId?.ToString() ?? string.Empty },
                    { nameof(Gap.PositionId), gapToSave.PositionId.ToString() }
            });

            Logger?.LogInformation("Begin saving gap with id '{id}'...", gapToSave.Id);

            try
            {
                await UnitOfWork.GetRepository<IGapRepository>().Save(Mapper.Map<Data.Entities.Gap>(gapToSave));
                await UnitOfWork.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save gap with id '{id}'.", gapToSave.Id);
                throw;
            }

            Logger?.LogInformation("Completed saving gap with id '{id}'.", gapToSave.Id);
        }

        #endregion

        #region Internal Methods

        internal async Task<bool> CheckIfExists(int groupId, int? activityId, int positionId)
        {
            Gap? gap = await GetByGroupActivityAndPosition(groupId, activityId, positionId);

            return gap != null;
        }

        #endregion
    }
}
