using Arc.Dst.CloudTims.Api.Data.Entities;

namespace Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories
{
    public interface IVehicleMakeRepository
    {
        #region Methods

        /// <summary>
        /// Retrieves all the vehicle makes currently in the data source.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <returns>Collection of vehicle makes if any exist, otherwise and empty collection.</returns>
        Task<IList<ReturnType>> GetAll<ReturnType>();

        /// <summary>
        /// Retrieves the vehicle make with the specified id.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="id">Unique identifier of the vehicle make to get.</param>
        /// <returns>Vehicle make if the id exists, otherwise null.</returns>
        Task<ReturnType?> GetByIdAsync<ReturnType>(object id);

        /// <summary>
        /// Retrieves the make of the vehicle by its name.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="name">Name of the vehicle make to retrieve.</param>
        /// <returns>Vehicle make if one exists for the name, otherwise null.</returns>
        Task<ReturnType?> GetByName<ReturnType>(string name);

        /// <summary>
        /// Saves the passed vehicle make in the data source.
        /// </summary>
        /// <param name="vehicleMakeToSave">Vehicle make to be saved.</param>
        Task Save(VehicleMake vehicleMakeToSave);

        #endregion
    }
}
