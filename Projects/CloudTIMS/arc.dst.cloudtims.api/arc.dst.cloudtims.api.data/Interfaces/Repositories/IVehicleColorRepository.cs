using Arc.Dst.CloudTims.Api.Data.Entities;

namespace Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories
{
    public interface IVehicleColorRepository
    {
        #region Methods

        /// <summary>
        /// Retrieves all the vehicle colors that exist in the data source.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <returns>Collection of vehicle colors if any exist, otherwise an empty collection.</returns>
        Task<IList<ReturnType>> GetAll<ReturnType>();

        /// <summary>
        /// Retrieves the vehicle color with the specified code and name.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="code">Code to retrieve the vehicle color with.</param>
        /// <param name="name">Name to retrieve the vehicle color with.</param>
        /// <returns>Vehicle color if ones exists with the specified code and name, otherwise null.</returns>
        Task<ReturnType?> GetByCodeAndName<ReturnType>(string code, string name);

        /// <summary>
        /// Retrieves the vehicle color with the specified id.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="id">Unique identifier of the vehicle color to get.</param>
        /// <returns>Vehicle color if the id exists, otherwise null.</returns>
        Task<ReturnType?> GetByIdAsync<ReturnType>(object id);

        /// <summary>
        /// Saves the passed vehicle color in the data source.
        /// </summary>
        /// <param name="vehicleColorToSave">Vehicle color details to be saved.</param>
        Task Save(VehicleColor vehicleColorToSave);

        #endregion
    }
}
