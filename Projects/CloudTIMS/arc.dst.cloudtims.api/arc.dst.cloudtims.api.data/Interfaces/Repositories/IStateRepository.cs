using Arc.Dst.CloudTims.Api.Data.Entities;

namespace Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories
{
    public interface IStateRepository
    {
        #region Methods

        /// <summary>
        /// Retrieves all of the states currently in the system.
        /// </summary>
        /// <typeparam name="ReturnType">Type to returns the states as.</typeparam>
        /// <returns>Collection of states if any exist, otherwise an empty collection.</returns>
        Task<IList<ReturnType>> GetAll<ReturnType>();

        /// <summary>
        /// Retrieves the state with the specified id.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="id">Unique identifier of the state to get.</param>
        /// <returns>State if the id exists, otherwise null.</returns>
        Task<ReturnType?> GetByIdAsync<ReturnType>(object id);

        /// <summary>
        /// Saves the passed state in the data source.
        /// </summary>
        /// <param name="state">Instance of a state to be saved.</param>
        /// <param name="userName">Name of the user that is performing the save.</param>
        Task Save(State state, string userName);

        #endregion
    }
}
