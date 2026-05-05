using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Base;
using Arc.Dst.CloudTims.Api.Services.Exceptions;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Services
{
    public class VehicleModelService(ILogger<VehicleModelService> logger, ICloudTimsUnitOfWork unitOfWork, ISecurityService securityService, IMapper mapper)
        : RepositoryServiceBase(logger, unitOfWork, securityService, mapper), IVehicleModelService
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all of the vehicle models in the system.
        /// </summary>
        /// <returns>Collection of vehicle models if any exist, otherwise an empty collection.</returns>
        public async Task<IList<VehicleModel>> GetAll()
        {
            Logger?.LogInformation("Begin getting all vehicle models...");

            IList<VehicleModel> vehicleModels = [];

            try
            {
                vehicleModels = await UnitOfWork.GetRepository<IVehicleModelRepository>().GetAll<VehicleModel>();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get all vehicle models.");
                throw;
            }

            Logger?.LogInformation("Completed getting all vehicle models - found: {foundCount}.", vehicleModels.Count);

            return vehicleModels;
        }

        /// <summary>
        /// Retrieves the vehicle model with the specified name and make.
        /// </summary>
        /// <param name="name">Name of the vehicle model to get.</param>
        /// <param name="makeId">Identifier of the make to get with.</param>
        /// <returns>Vehicle model if one exists, otherwise null.</returns>
        public async Task<VehicleModel?> GetByNameAndMake(string name, int makeId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));
            ArgumentOutOfRangeException.ThrowIfLessThan(makeId, 1, nameof(makeId));

            Logger?.LogInformation("Begin getting vehicle model by name '{name}' and make '{makeId}'...", name, makeId);

            VehicleModel? vehicleModel = null;

            try
            {
                vehicleModel = await UnitOfWork.GetRepository<IVehicleModelRepository>().GetByNameAndMakeId<VehicleModel>(name, makeId);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get vehicle model by name '{name}' and make '{makeId}'.", name, makeId);
                throw;
            }

            Logger?.LogInformation("Completed getting vehicle model by name '{name}' and make '{makeId}' - found: {foundStatus}.", name, makeId, vehicleModel != null);

            return vehicleModel;
        }

        /// <summary>
        /// Saves the vehicle model.
        /// </summary>
        /// <param name="vehicleModelToSave">Details of the vehicle model to be saved.</param>
        public async Task Save(VehicleModel vehicleModelToSave)
        {
            ArgumentNullException.ThrowIfNull(vehicleModelToSave, nameof(vehicleModelToSave));
            ExistsAlreadyException.ThrowIfExists(() => CheckIfExists(vehicleModelToSave.Name, vehicleModelToSave.MakeId), nameof(VehicleModel),
                new Dictionary<string, string>
                {
                    { nameof(VehicleModel.Name), vehicleModelToSave.Name },
                    { nameof(VehicleModel.MakeId), vehicleModelToSave.MakeId.ToString() }
                });

            Logger?.LogInformation("Begin saving vehicle model with id '{id}'...", vehicleModelToSave.Id);

            try
            {
                await UnitOfWork.GetRepository<IVehicleModelRepository>().Save(Mapper.Map<Data.Entities.VehicleModel>(vehicleModelToSave));
                await UnitOfWork.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save vehicle model with id '{id}'.", vehicleModelToSave.Id);
                throw;
            }

            Logger?.LogInformation("Completed saving vehicle model with id '{id}'.", vehicleModelToSave.Id);
        }

        #endregion

        #region Internal Methods

        internal async Task<bool> CheckIfExists(string name, int makeId)
        {
            VehicleModel? vehicleModel = await GetByNameAndMake(name, makeId);

            return vehicleModel != null;
        }

        #endregion
    }
}
