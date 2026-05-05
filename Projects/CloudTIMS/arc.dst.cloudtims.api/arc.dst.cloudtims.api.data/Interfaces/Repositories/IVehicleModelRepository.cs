using Arc.Dst.CloudTims.Api.Data.Entities;

namespace Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories
{
    public interface IVehicleModelRepository
    {
        #region Methods

        /// <summary>
        /// Retrieves all the vehicle models currently in the data source.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <returns>Collection of vehicle models if any exist, otherwise an empty collection.</returns>
        Task<IList<ReturnType>> GetAll<ReturnType>();

        /// <summary>
        /// Retrieves the vehicle model with the specified id.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="id">Unique identifier of the vehicle model to get.</param>
        /// <returns>Vehicle model if the id exists, otherwise null.</returns>
        Task<ReturnType?> GetByIdAsync<ReturnType>(object id);

        /// <summary>
        /// Retrieves the vehicle model with the specified name and make id.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the result as.</typeparam>
        /// <param name="name">Name of the vehicle model to retrieve.</param>
        /// <param name="makeId">Id of the make for the vehicle model to retrieve.</param>
        /// <returns>Vehicle model if one exists for the name and make id, otherwise null.</returns>
        Task<ReturnType?> GetByNameAndMakeId<ReturnType>(string name, int makeId);

        /// <summary>
        /// Saves the vehicle model in the data source.
        /// </summary>
        /// <param name="vehicleModelToSave">Vehicle model to be saved.</param>
        Task Save(VehicleModel vehicleModelToSave);

        #endregion
    }
}
