using Arc.Dst.CloudTims.Api.Services.Models;

namespace Arc.Dst.CloudTims.Api.Services.Interfaces
{
    public interface IGapService
    {
        #region Methods

        /// <summary>
        /// Retrieves all the GAPs from the system.
        /// </summary>
        /// <returns>Collection of GAPs if any exist, otherwise an empty collection.</returns>
        Task<IList<Gap>> GetAll();

        /// <summary>
        /// Retrieves the GAPs that have the specified group id.
        /// </summary>
        /// <param name="groupId">Identifier of the group to get GAPs for.</param>
        /// <returns>Collection of GAPs if any have the group id, otherwise an empty collection.</returns>
        Task<IList<Gap>> GetByGroup(int groupId);

        /// <summary>
        /// Retrieves the GAP with the specified group, activity and position.
        /// </summary>
        /// <param name="groupId">Identifier of the group to get.</param>
        /// <param name="activityId">Identifier of the activity to get.</param>
        /// <param name="positionId">Identifier of the position to get.</param>
        /// <returns>Gap if any exist for the specified criteria, otherwise null.</returns>
        Task<Gap?> GetByGroupActivityAndPosition(int groupId, int? activityId, int positionId);

        /// <summary>
        /// Retrieves the GAPs that have the specified group and activity ids.
        /// </summary>
        /// <param name="groupId">Identifier of the group to get.</param>
        /// <param name="activityId">Identifier of the activity to get.</param>
        /// <returns>Collection of GAPs if any have the group and activity ids, otherwise an empty collection.</returns>
        Task<IList<Gap>> GetByGroupAndActivity(int groupId, int? activityId);

        /// <summary>
        /// Saves the passed gap.
        /// </summary>
        /// <param name="gapToSave">Details to be saved.</param>
        Task Save(Gap gapToSave);

        #endregion
    }
}
