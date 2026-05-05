using Arc.Dst.CloudTims.Api.Services.Models;

namespace Arc.Dst.CloudTims.Api.Services.Interfaces
{
    public interface IGroupService
    {
        #region Methods

        /// <summary>
        /// Retrieves all the groups in the system.
        /// </summary>
        /// <returns>Collection of groups if any exist, otherwise an empty collection.</returns>
        Task<IList<Group>> GetAll();

        /// <summary>
        /// Retrieves the group with the specified group id.
        /// </summary>
        /// <param name="code">Code to get the group with.</param>
        /// <returns>Group if one exists for the code, otherwise null.</returns>
        Task<Group?> GetByCode(string code);

        /// <summary>
        /// Saves the passed group.
        /// </summary>
        /// <param name="groupToSave">Group details to be saved.</param>
        Task Save(Group groupToSave);

        #endregion
    }
}
