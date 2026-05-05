using Arc.Dst.CloudTims.Api.Data.Entities;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using AutoMapper;
using Common.Data.GenericRepository;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Data.Repositories
{
    public class GapRepository(IDataContext dataContext, ILogger<GapRepository> logger, IMapper mapper)
        : GenericRepository<Gap>(dataContext, logger, mapper), IGapRepository
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all the GAPs currently in the data source.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <returns>Collection of GAPs if any exist, otherwise an empty collection.</returns>
        public async Task<IList<ReturnType>> GetAll<ReturnType>()
        {
            Logger?.LogInformation("Begin getting all GAPs...");

            IList<ReturnType> gaps = [];

            try
            {
                gaps = await GetAsync<ReturnType>();
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Unable to retrieve GAPs.");
                throw;
            }

            Logger?.LogInformation("Completed getting all GAPs - found: {foundCount}.", gaps.Count);

            return gaps;
        }

        /// <summary>
        /// Retrieves the GAPs that have the specified group.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="groupId">Identifier of the group to find GAPs for.</param>
        /// <returns>Collection of GAPs if any exists for the group, otherwise an empty collection.</returns>
        public async Task<IList<ReturnType>> GetByGroup<ReturnType>(int groupId)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(groupId, 1, nameof(groupId));

            Logger?.LogInformation("Begin getting Gaps for group id '{groupId}'...", groupId);

            IList<ReturnType> gaps = [];

            try
            {
                gaps = await GetAsync<ReturnType>(g => g.GroupId.Equals(groupId));
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Unable to get Gaps for group id '{groupId}'.", groupId);
                throw;
            }

            Logger?.LogInformation("Completed getting Gaps for group id '{groupId}' - found: {gapsCount} gaps.", groupId, gaps.Count);

            return gaps;
        }

        /// <summary>
        /// Retrieves the GAP by its group, activity and position.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="groupId">Identifier of the group to get the GAP for.</param>
        /// <param name="activityId">Identifier of the activity to get the GAP for.</param>
        /// <param name="positionId">Identifier of the position to get the GAP for.</param>
        /// <returns>GAP if one exists for the ids, otherwise null.</returns>
        public async Task<ReturnType?> GetByGroupActivityAndPosition<ReturnType>(int groupId, int? activityId, int positionId)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(groupId, 1, nameof(groupId));
            if (activityId.HasValue)
            {
                ArgumentOutOfRangeException.ThrowIfLessThan(activityId.Value, 1, nameof(activityId));
            }
            ArgumentOutOfRangeException.ThrowIfLessThan(positionId, 1, nameof(positionId));

            Logger?.LogInformation("Begin getting GAP for group id '{groupId}' and activity id '{activityId}' and position id '{positionId}'...",
                groupId, activityId ?? -1, positionId);

            ReturnType? gap = default;

            try
            {
                gap = await GetOneAsync<ReturnType>(g => g.GroupId.Equals(groupId) && g.PositionId.Equals(positionId) && (activityId == null || g.ActivityId.Equals(activityId)));
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Unable to get GAP for group id '{groupId}' and activity id '{activityId}' and position id '{positionId}'.", groupId, activityId ?? -1, positionId);
                throw;
            }

            Logger?.LogInformation("Completed getting GAP for group id '{groupId}' and activity id '{activityId}' and position id '{positionId} - found: {foundStatus}.'...",
                groupId, activityId ?? -1, positionId, gap != null);

            return gap;
        }

        /// <summary>
        /// Retrieves the GAPs by the group and activity.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="groupId">Identifier of the group to get GAPs for.</param>
        /// <param name="activityId">Identifier of the activity get GAPs for.</param>
        /// <returns>Collection of GAPs if any are found for the group and activity, otherwise an empty collection.</returns>
        public async Task<IList<ReturnType>> GetByGroupAndActivity<ReturnType>(int groupId, int? activityId)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(groupId, 1, nameof(groupId));
            if (activityId.HasValue)
            {
                ArgumentOutOfRangeException.ThrowIfLessThan(activityId.Value, 1, nameof(activityId));
            }

            Logger?.LogInformation("Begin getting GAP by group id '{groupId}' and activity id '{activityId}'...", groupId, activityId ?? -1);

            IList<ReturnType> gaps = [];

            try
            {
                gaps = await GetAsync<ReturnType>(g => g.GroupId.Equals(groupId) && (activityId == null || g.ActivityId.Equals(activityId)));
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Unable to get GAP with group id '{groupId}' and activity id '{activityId}'.", groupId, activityId ?? -1);
                throw;
            }

            Logger?.LogInformation("Completed getting GAP by group id '{groupId}' and activity id '{activityId}' - found: {gapCount}.", groupId, activityId ?? -1, gaps.Count);

            return gaps;
        }

        /// <summary>
        /// Saves the passed GAP in the data source.
        /// </summary>
        /// <param name="gapToSave">GAP to be saved.</param>
        public async Task Save(Gap gapToSave)
        {
            ArgumentNullException.ThrowIfNull(gapToSave, nameof(gapToSave));

            Logger?.LogInformation("Begin saving gap with id '{id}'...", gapToSave.Id);

            try
            {
                if (gapToSave.Id <= 0)
                {
                    await InsertAsync(gapToSave);
                }
                else
                {
                    await UpdateAsync(gapToSave);
                }
            } 
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save gap with id '{id}'.", gapToSave.Id);
                throw;
            }

            Logger?.LogInformation("Completed saving gap with id '{id}'.", gapToSave.Id);
        }

        #endregion
    }
}
