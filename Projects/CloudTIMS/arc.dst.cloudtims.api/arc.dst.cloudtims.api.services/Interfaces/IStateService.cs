using Arc.Dst.CloudTims.Api.Services.Models;

namespace Arc.Dst.CloudTims.Api.Services.Interfaces
{
    public interface IStateService
    {
        #region Methods

        /// <summary>
        /// Retrieves all of the states currently in the system.
        /// </summary>
        /// <returns>Collection of states if any exist, otherwise an empty collection.</returns>
        Task<IList<State>> GetAll();

        /// <summary>
        /// Saves the passed state in the data source.
        /// </summary>
        /// <param name="state">State to be saved.</param>
        Task Save(State state);

        #endregion
    }
}
