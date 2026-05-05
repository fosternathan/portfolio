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
    public class PositionService(ILogger<PositionService> logger, ICloudTimsUnitOfWork unitOfWork, ISecurityService securityService, IMapper mapper)
        : RepositoryServiceBase(logger, unitOfWork, securityService, mapper), IPositionService
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all of the positions currently in the system.
        /// </summary>
        /// <returns>Collection of positions if any exist, otherwise an empty collection.</returns>
        public async Task<IList<Position>> GetAll()
        {
            Logger?.LogInformation("Begin getting all positions...");

            IList<Position> positions = [];

            try
            {
                positions = await UnitOfWork.GetRepository<IPositionRepository>().GetAll<Position>();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get all positions.");
                throw;
            }

            return positions;
        }

        /// <summary>
        /// Retrieves the position with the specified code.
        /// </summary>
        /// <param name="code">Code to get the position with.</param>
        /// <returns>Position if one exists for the code, otherwise null.</returns>
        public async Task<Position?> GetByCode(string code)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(code, nameof(code));

            Logger?.LogInformation("Begin getting position with code '{code}'...", code);

            Position? position = null;

            try
            {
                position = await UnitOfWork.GetRepository<IPositionRepository>().GetByCode<Position>(code);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get position with code '{code}'.", code);
                throw;
            }

            Logger?.LogInformation("Completed getting position with code '{code}' - found: {foundStatus}.", code, position != null);

            return position;
        }

        /// <summary>
        /// Saves the position.
        /// </summary>
        /// <param name="positionToSave">Details of the position to be saved.</param>
        public async Task Save(Position positionToSave)
        {
            ArgumentNullException.ThrowIfNull(positionToSave, nameof(positionToSave));
            ExistsAlreadyException.ThrowIfExists(() => CheckIfExists(positionToSave.Code), nameof(Position), new Dictionary<string, string>
            {
                { nameof(Position.Code), positionToSave.Code }
            });

            Logger?.LogInformation("Begin saving position with id '{id}'...", positionToSave.Id);

            try
            {
                await UnitOfWork.GetRepository<IPositionRepository>().Save(Mapper.Map<Data.Entities.Position>(positionToSave));
                await UnitOfWork.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save position with id '{id}'.", positionToSave.Id);
                throw;
            }

            Logger?.LogInformation("Completed saving position with id '{id}'.", positionToSave.Id);
        }

        #endregion

        #region Internal Methods

        internal async Task<bool> CheckIfExists(string code)
        {
            Position? position = await GetByCode(code);

            return position != null;
        }

        #endregion
    }
}
