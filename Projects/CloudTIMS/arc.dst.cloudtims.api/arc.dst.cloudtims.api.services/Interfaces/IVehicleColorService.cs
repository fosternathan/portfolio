using Arc.Dst.CloudTims.Api.Services.Models;

namespace Arc.Dst.CloudTims.Api.Services.Interfaces
{
    public interface IVehicleColorService
    {
        #region Methods

        /// <summary>
        /// Retrieves all the vehicle colors that exist in the system.
        /// </summary>
        /// <returns>Collection of vehicle colors if any exist, otherwise an empty collection.</returns>
        Task<IList<VehicleColor>> GetAll();

        /// <summary>
        /// Retrieves the vehicle color with the specified code and name.
        /// </summary>
        /// <param name="code">Code to get the vehicle color with.</param>
        /// <param name="name">Name to get the vehicle color with.</param>
        /// <returns>Vehicle color if one exists for the criteria, otherwise null.</returns>
        Task<VehicleColor?> GetByCodeAndName(string code, string name);

        /// <summary>
        /// Saves the passed vehicle color.
        /// </summary>
        /// <param name="vehicleColorToSave">Details of the vehicle color to be saved.</param>
        Task Save(VehicleColor vehicleColorToSave);

        #endregion
    }
}
