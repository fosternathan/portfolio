using Arc.Dst.CloudTims.Api.Data.Entities;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using AutoMapper;
using Common.Data.GenericRepository;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Data.Repositories
{
    public class VehicleColorRepository(IDataContext dataContext, ILogger<VehicleColorRepository> logger, IMapper mapper)
        : GenericRepository<VehicleColor>(dataContext, logger, mapper), IVehicleColorRepository
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all the vehicle colors that exist in the data source.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <returns>Collection of vehicle colors if any exist, otherwise an empty collection.</returns>
        public async Task<IList<ReturnType>> GetAll<ReturnType>()
        {
            Logger?.LogInformation("Begin getting all vehicle colors...");

            IList<ReturnType> vehicleColors = [];

            try
            {
                vehicleColors = await GetAsync<ReturnType>();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to retrieve vehicle colors.");
                throw;
            }

            Logger?.LogInformation("Completed getting all vehicle colors - found: {vehicleColorsCount}.", vehicleColors.Count);

            return vehicleColors;
        }

        /// <summary>
        /// Retrieves the vehicle color with the specified code and name.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="code">Code to retrieve the vehicle color with.</param>
        /// <param name="name">Name to retrieve the vehicle color with.</param>
        /// <returns>Vehicle color if ones exists with the specified code and name, otherwise null.</returns>
        public async Task<ReturnType?> GetByCodeAndName<ReturnType>(string code, string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(code, nameof(code));
            ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));

            Logger?.LogInformation("Begin getting vehicle color for code '{code}' and '{name}'...", code, name);

            ReturnType? vehicleColor = default;

            try
            {
                vehicleColor = await GetOneAsync<ReturnType>(g => g.Code.Equals(code) && g.Name.Equals(name));
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to retrieve vehicle with code '{code}' and '{name}'.", code, name);
                throw;
            }

            Logger?.LogInformation("Completed getting vehicle color for code '{code}' and '{name}' - found: {foundStatus}.", code, name, vehicleColor != null);

            return vehicleColor;
        }

        /// <summary>
        /// Saves the passed vehicle color in the data source.
        /// </summary>
        /// <param name="vehicleColorToSave">Vehicle color details to be saved.</param>
        public async Task Save(VehicleColor vehicleColorToSave)
        {
            ArgumentNullException.ThrowIfNull(vehicleColorToSave, nameof(vehicleColorToSave));

            Logger?.LogInformation("Begin saving vehicle color with id '{vehicleColorId}'...", vehicleColorToSave.Id);

            try
            {
                if (vehicleColorToSave.Id <= 0)
                {
                    await InsertAsync(vehicleColorToSave);
                }
                else
                {
                    await UpdateAsync(vehicleColorToSave);
                }
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save vehicle color with id '{vehicleColorId}'.", vehicleColorToSave.Id);
                throw;
            }

            Logger?.LogInformation("Completed saving vehicle color with id '{vehicleColorId}.", vehicleColorToSave.Id);
        }

        #endregion
    }
}
