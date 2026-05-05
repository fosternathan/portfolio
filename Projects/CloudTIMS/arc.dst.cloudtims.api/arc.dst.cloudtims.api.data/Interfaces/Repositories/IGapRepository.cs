using Arc.Dst.CloudTims.Api.Data.Entities;

namespace Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories
{
    public interface IGapRepository
    {
        #region Methods

        /// <summary>
        /// Retrieves all the GAPs currently in the data source.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <returns>Collection of GAPs if any exist, otherwise an empty collection.</returns>
        Task<IList<ReturnType>> GetAll<ReturnType>();

        /// <summary>
        /// Retrieves the GAPs that have the specified group.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="groupId">Identifier of the group to find GAPs for.</param>
        /// <returns>Collection of GAPs if any exists for the group, otherwise an empty collection.</returns>
        Task<IList<ReturnType>> GetByGroup<ReturnType>(int groupId);

        /// <summary>
        /// Retrieves the GAP by its group, activity and position.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="groupId">Identifier of the group to get the GAP for.</param>
        /// <param name="activityId">Identifier of the activity to get the GAP for.</param>
        /// <param name="positionId">Identifier of the position to get the GAP for.</param>
        /// <returns>GAP if one exists for the ids, otherwise null.</returns>
        Task<ReturnType?> GetByGroupActivityAndPosition<ReturnType>(int groupId, int? activityId, int positionId);

        /// <summary>
        /// Retrieves the GAPs by the group and activity.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="groupId">Identifier of the group to get GAPs for.</param>
        /// <param name="activityId">Identifier of the activity get GAPs for.</param>
        /// <returns>Collection of GAPs if any are found for the group and activity, otherwise an empty collection.</returns>
        Task<IList<ReturnType>> GetByGroupAndActivity<ReturnType>(int groupId, int? activityId);

        /// <summary>
        /// Retrieves the gap with the specified id.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="id">Unique identifier of the gap to get.</param>
        /// <returns>Gap if the id exists, otherwise null.</returns>
        Task<ReturnType?> GetByIdAsync<ReturnType>(object id);

        /// <summary>
        /// Saves the passed GAP in the data source.
        /// </summary>
        /// <param name="gapToSave">GAP to be saved.</param>
        Task Save(Gap gapToSave);

        #endregion
    }
}
