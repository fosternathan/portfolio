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
    public class VehicleColorService(ILogger<VehicleColorService> logger, ICloudTimsUnitOfWork unitOfWork, ISecurityService securityService, IMapper mapper)
        : RepositoryServiceBase(logger, unitOfWork, securityService, mapper), IVehicleColorService
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all the vehicle colors that exist in the system.
        /// </summary>
        /// <returns>Collection of vehicle colors if any exist, otherwise an empty collection.</returns>
        public async Task<IList<VehicleColor>> GetAll()
        {
            Logger?.LogInformation("Begin getting all vehicle colors...");

            IList<VehicleColor> vehicleColors = [];

            try
            {
                vehicleColors = await UnitOfWork.GetRepository<IVehicleColorRepository>().GetAll<VehicleColor>();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get all vehicle colors.");
                throw;
            }

            Logger?.LogInformation("Completed getting all vehicle colors - found: {vehicleColorCount}.", vehicleColors.Count);

            return vehicleColors;
        }

        /// <summary>
        /// Retrieves the vehicle color with the specified code and name.
        /// </summary>
        /// <param name="code">Code to get the vehicle color with.</param>
        /// <param name="name">Name to get the vehicle color with.</param>
        /// <returns>Vehicle color if one exists for the criteria, otherwise null.</returns>
        public async Task<VehicleColor?> GetByCodeAndName(string code, string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(code, nameof(code)); 
            ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));

            Logger?.LogInformation("Begin getting vehicle color for code '{code}' and name '{name}'...", code, name);

            VehicleColor? vehicleColor = null;

            try
            {
                vehicleColor = await UnitOfWork.GetRepository<IVehicleColorRepository>().GetByCodeAndName<VehicleColor>(code, name);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get vehicle color for code '{code}' and name '{name}'.", code, name);
                throw;
            }

            Logger?.LogInformation("Completed getting vehicle color for code '{code}' and name '{name}' - found: {foundStatus}.", code, name, vehicleColor != null);

            return vehicleColor;
        }

        /// <summary>
        /// Saves the passed vehicle color.
        /// </summary>
        /// <param name="vehicleColorToSave">Details of the vehicle color to be saved.</param>
        public async Task Save(VehicleColor vehicleColorToSave)
        {
            ArgumentNullException.ThrowIfNull(vehicleColorToSave, nameof(vehicleColorToSave));
            ExistsAlreadyException.ThrowIfExists(() => CheckIfExists(vehicleColorToSave.Code, vehicleColorToSave.Name),
                nameof(VehicleColor), new Dictionary<string, string>
                {
                    { nameof(VehicleColor.Code), vehicleColorToSave.Code },
                    { nameof(VehicleColor.Name), vehicleColorToSave.Name }
                }
            );

            Logger?.LogInformation("Begin saving vehicle color with id '{id}'...", vehicleColorToSave.Id);

            try
            {
                await UnitOfWork.GetRepository<IVehicleColorRepository>().Save(Mapper.Map<Data.Entities.VehicleColor>(vehicleColorToSave));
                await UnitOfWork.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save vehicle color with id '{id}',", vehicleColorToSave.Id);
                throw;
            }

            Logger?.LogInformation("Completed saving vehicle color with id '{id}'.", vehicleColorToSave.Id);
        }

        #endregion

        #region Internal Methods

        internal async Task<bool> CheckIfExists(string code, string name)
        {
            VehicleColor? vehicleColor = await GetByCodeAndName(code, name);

            return vehicleColor != null;
        }

        #endregion
    }
}
