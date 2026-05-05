using Arc.Dst.CloudTims.Api.Services.Models;

namespace Arc.Dst.CloudTims.Api.Services.Interfaces
{
    public interface IVehicleModelService
    {
        #region Methods

        /// <summary>
        /// Retrieves all of the vehicle models in the system.
        /// </summary>
        /// <returns>Collection of vehicle models if any exist, otherwise an empty collection.</returns>
        Task<IList<VehicleModel>> GetAll();

        /// <summary>
        /// Retrieves the vehicle model with the specified name and make.
        /// </summary>
        /// <param name="name">Name of the vehicle model to get.</param>
        /// <param name="makeId">Identifier of the make to get with.</param>
        /// <returns>Vehicle model if one exists, otherwise null.</returns>
        Task<VehicleModel?> GetByNameAndMake(string name, int makeId);

        /// <summary>
        /// Saves the vehicle model.
        /// </summary>
        /// <param name="vehicleModelToSave">Details of the vehicle model to be saved.</param>
        Task Save(VehicleModel vehicleModelToSave);

        #endregion
    }
}
