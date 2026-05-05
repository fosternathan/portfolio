using Arc.Dst.CloudTims.Api.Data.Entities;

namespace Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories
{
    public interface IPositionRepository
    {
        #region Methods

        /// <summary>
        /// Retrieves all the positions from the data source.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <returns>Collection of positions if any exist, otherwise an empty collection.</returns>
        Task<IList<ReturnType>> GetAll<ReturnType>();

        /// <summary>
        /// Retrieves the position with the specified code.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="code">Code to get the position for.</param>
        /// <returns>Position if one exists for the code, otherwise null.</returns>
        Task<ReturnType?> GetByCode<ReturnType>(string code);

        /// <summary>
        /// Retrieves the position with the specified id.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="id">Unique identifier of the position to get.</param>
        /// <returns>Position if the id exists, otherwise null.</returns>
        Task<ReturnType?> GetByIdAsync<ReturnType>(object id);

        /// <summary>
        /// Saves the passed position in the data source.
        /// </summary>
        /// <param name="positionToSave">Position to be saved.</param>
        Task Save(Position positionToSave);

        #endregion
    }
}
