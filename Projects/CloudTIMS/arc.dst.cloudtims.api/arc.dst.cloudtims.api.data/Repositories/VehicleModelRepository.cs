using Arc.Dst.CloudTims.Api.Data.Entities;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using AutoMapper;
using Common.Data.GenericRepository;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Data.Repositories
{
    public class VehicleModelRepository(IDataContext dataContext, ILogger<VehicleModelRepository> logger, IMapper mapper)
        :GenericRepository<VehicleModel>(dataContext, logger, mapper), IVehicleModelRepository
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all the vehicle models currently in the data source.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <returns>Collection of vehicle models if any exist, otherwise an empty collection.</returns>
        public async Task<IList<ReturnType>> GetAll<ReturnType>()
        {
            Logger?.LogInformation("Begin getting all vehicle models...");

            IList<ReturnType> vehicleModels = [];

            try
            {
                vehicleModels = await GetAsync<ReturnType>();
            } 
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to retrieve all vehicle models.");
                throw;
            }

            Logger?.LogInformation("Completed getting all vehicle models - found: {vehicleModelsCount}.", vehicleModels.Count);

            return vehicleModels;
        }

        /// <summary>
        /// Retrieves the vehicle model with the specified name and make id.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the result as.</typeparam>
        /// <param name="name">Name of the vehicle model to retrieve.</param>
        /// <param name="makeId">Id of the make for the vehicle model to retrieve.</param>
        /// <returns>Vehicle model if one exists for the name and make id, otherwise null.</returns>
        public async Task<ReturnType?> GetByNameAndMakeId<ReturnType>(string name, int makeId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));
            ArgumentOutOfRangeException.ThrowIfLessThan(makeId, 1, nameof(makeId));

            Logger?.LogInformation("Begin getting vehicle model with name '{name}' and make id '{makeId}'...", name, makeId);

            ReturnType? vehicleModel = default;

            try
            {
                vehicleModel = await GetOneAsync<ReturnType>(g => g.Name.Equals(name) && g.MakeId.Equals(makeId));
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get vehicle model with name '{name}' and make id '{makeId}'.", name, makeId);
                throw;
            }

            Logger?.LogInformation("Completed getting vehicle model with name '{name}' and make id '{makeId}' - found: {foundStatus}.", name, makeId, vehicleModel != null);

            return vehicleModel;
        }

        /// <summary>
        /// Saves the vehicle model in the data source.
        /// </summary>
        /// <param name="vehicleModelToSave">Vehicle model to be saved.</param>
        public async Task Save(VehicleModel vehicleModelToSave)
        {
            ArgumentNullException.ThrowIfNull(vehicleModelToSave, nameof(vehicleModelToSave));

            Logger?.LogInformation("Begin saving vehicle model with id '{id}'...", vehicleModelToSave.Id);

            try
            {
                if (vehicleModelToSave.Id <= 0)
                {
                    await InsertAsync(vehicleModelToSave);
                }
                else
                {
                    await UpdateAsync(vehicleModelToSave);
                }
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save vehicle model with id '{id}'.", vehicleModelToSave.Id);
                throw;
            }

            Logger?.LogInformation("Completed saving vehicle model with id '{id}'.", vehicleModelToSave.Id);
        }

        #endregion
    }
}
