using Arc.Dst.CloudTims.Api.Services.Models;

namespace Arc.Dst.CloudTims.Api.Services.Interfaces
{
    public interface IVehicleMakeService
    {
        #region Methods

        /// <summary>
        /// Retrieves all the vehicle makes from the system.
        /// </summary>
        /// <returns>Collection of vehicle makes if any exist, otherwise an empty collection.</returns>
        Task<IList<VehicleMake>> GetAll();

        /// <summary>
        /// Retrieves the vehicle make with the specified name.
        /// </summary>
        /// <param name="name">Name of the make to get.</param>
        /// <returns>Vehicle make if one exists, otherwise null.</returns>
        Task<VehicleMake?> GetByName(string name);

        /// <summary>
        /// Saves the vehicle make.
        /// </summary>
        /// <param name="vehicleMakeToSave">Details of the vehicle make to be saved.</param>
        Task Save(VehicleMake? vehicleMakeToSave);

        #endregion
    }
}
