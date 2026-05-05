using Arc.Dst.CloudTims.Api.Data.Entities;

namespace Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories
{
    public interface IGroupRepository
    {
        #region Methods

        /// <summary>
        /// Retrieves all the groups from the data source.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <returns>Collection of groups if any exist, otherwise an empty collection.</returns>
        Task<IList<ReturnType>> GetAll<ReturnType>();

        /// <summary>
        /// Retrieves the group with the specified code.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="code">Code to get the group with.</param>
        /// <returns>Group if one exists for the code, otherwise null.</returns>
        Task<ReturnType?> GetByCode<ReturnType>(string code);

        /// <summary>
        /// Retrieves the group with the specified id.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="id">Unique identifier of the group to get.</param>
        /// <returns>Group if the id exists, otherwise null.</returns>
        Task<ReturnType?> GetByIdAsync<ReturnType>(object id);

        /// <summary>
        /// Saves the passed group.
        /// </summary>
        /// <param name="groupToSave">Group to be saved.</param>
        Task Save(Group groupToSave);

        #endregion
    }
}
