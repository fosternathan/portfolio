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
    public class VehicleMakeService(ILogger<VehicleMakeService> logger, ICloudTimsUnitOfWork unitOfWork, ISecurityService securityService, IMapper mapper)
        : RepositoryServiceBase(logger, unitOfWork, securityService, mapper), IVehicleMakeService
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all the vehicle makes from the system.
        /// </summary>
        /// <returns>Collection of vehicle makes if any exist, otherwise an empty collection.</returns>
        public async Task<IList<VehicleMake>> GetAll()
        {
            Logger?.LogInformation("Begin getting all vehicle makes...");

            IList<VehicleMake> vehicleMakes = [];

            try
            {
                vehicleMakes = await UnitOfWork.GetRepository<IVehicleMakeRepository>().GetAll<VehicleMake>();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get all vehicle makes");
                throw;
            }

            Logger?.LogInformation("Completed getting all vehicle makes - found: {foundCount}.", vehicleMakes.Count);

            return vehicleMakes;
        }

        /// <summary>
        /// Retrieves the vehicle make with the specified name.
        /// </summary>
        /// <param name="name">Name of the make to get.</param>
        /// <returns>Vehicle make if one exists, otherwise null.</returns>
        public async Task<VehicleMake?> GetByName(string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));

            Logger?.LogInformation("Begin getting vehicle make with name '{name}'...", name);

            VehicleMake? vehicleMake = null;

            try
            {
                vehicleMake = await UnitOfWork.GetRepository<IVehicleMakeRepository>().GetByName<VehicleMake>(name);
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Unable to get vehicle make with name '{name}'.", name);
                throw;
            }

            Logger?.LogInformation("Completed getting vehicle make with name '{name}' - found: {foundStatus}.", name, vehicleMake != null);

            return vehicleMake;
        }

        /// <summary>
        /// Saves the vehicle make.
        /// </summary>
        /// <param name="vehicleMakeToSave">Details of the vehicle make to be saved.</param>
        public async Task Save(VehicleMake? vehicleMakeToSave)
        {
            ArgumentNullException.ThrowIfNull(vehicleMakeToSave, nameof(vehicleMakeToSave));
            ExistsAlreadyException.ThrowIfExists(() => CheckIfExists(vehicleMakeToSave.Name), nameof(VehicleMake), new Dictionary<string, string> 
            {
                { nameof(VehicleMake.Name), vehicleMakeToSave.Name }
            });

            Logger?.LogInformation("Begin saving vehicle make with id '{id}'...", vehicleMakeToSave.Id);

            try
            {
                await UnitOfWork.GetRepository<IVehicleMakeRepository>().Save(Mapper.Map<Data.Entities.VehicleMake>(vehicleMakeToSave));
                await UnitOfWork.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save vehicle make with id '{id}'.", vehicleMakeToSave.Id);
                throw;
            }

            Logger?.LogInformation("Completed saving vehicle make with id '{id}'.", vehicleMakeToSave.Id);
        }

        #endregion

        #region Internal Methods

        internal async Task<bool> CheckIfExists(string name)
        {
            VehicleMake? vehicleMake = await GetByName(name);

            return vehicleMake != null;
        }

        #endregion
    }
}
