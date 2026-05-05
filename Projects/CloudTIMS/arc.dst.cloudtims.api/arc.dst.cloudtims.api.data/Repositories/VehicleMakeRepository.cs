using Arc.Dst.CloudTims.Api.Data.Entities;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using AutoMapper;
using Common.Data.GenericRepository;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Data.Repositories
{
    public class VehicleMakeRepository(IDataContext dataContext, ILogger<VehicleMakeRepository> logger, IMapper mapper)
        :GenericRepository<VehicleMake>(dataContext, logger, mapper), IVehicleMakeRepository
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all the vehicle makes currently in the data source.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <returns>Collection of vehicle makes if any exist, otherwise and empty collection.</returns>
        public async Task<IList<ReturnType>> GetAll<ReturnType>()
        {
            Logger?.LogInformation("Begin getting all vehicle makes...");

            IList<ReturnType> vehicleMakes = [];

            vehicleMakes = await GetAsync<ReturnType>();

            Logger?.LogInformation("Completed getting all vehicle makes - found: {vehicleMakesCount}.", vehicleMakes.Count);

            return vehicleMakes;
        }

        /// <summary>
        /// Retrieves the make of the vehicle by its name.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="name">Name of the vehicle make to retrieve.</param>
        /// <returns>Vehicle make if one exists for the name, otherwise null.</returns>
        public async Task<ReturnType?> GetByName<ReturnType>(string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));

            Logger?.LogInformation("Begin getting vehicle make with name '{name}'....", name);

            ReturnType? vehicleMake = default;

            try
            {
                vehicleMake = await GetOneAsync<ReturnType>(g => g.Name.Equals(name));
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get vehicle make with name '{name}'.", name);
                throw;
            }

            Logger?.LogInformation("Completed getting vehicle make with name '{name}' - found: {foundStatus}.", name, vehicleMake != null);

            return vehicleMake;
        }

        /// <summary>
        /// Saves the passed vehicle make in the data source.
        /// </summary>
        /// <param name="vehicleMakeToSave">Vehicle make to be saved.</param>
        public async Task Save(VehicleMake vehicleMakeToSave)
        {
            ArgumentNullException.ThrowIfNull(vehicleMakeToSave, nameof(vehicleMakeToSave));

            Logger?.LogInformation("Begin saving vehicle make with id '{id}'...", vehicleMakeToSave.Id);

            try
            {
                if (vehicleMakeToSave.Id <= 0)
                {
                    await InsertAsync(vehicleMakeToSave);
                }
                else
                {
                    await UpdateAsync(vehicleMakeToSave);
                }
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save vehicle make with id '{id}'.", vehicleMakeToSave.Id);
                throw;
            }

            Logger?.LogInformation("Completd saving vehicle make with id '{id}'.", vehicleMakeToSave.Id);
        }

        #endregion
    }
}
