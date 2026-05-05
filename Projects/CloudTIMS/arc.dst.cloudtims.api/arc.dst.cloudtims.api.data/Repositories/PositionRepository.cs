using Arc.Dst.CloudTims.Api.Data.Entities;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using AutoMapper;
using Common.Data.GenericRepository;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Data.Repositories
{
    public class PositionRepository(IDataContext dataContext, ILogger<PositionRepository> logger, IMapper mapper)
        : GenericRepository<Position>(dataContext, logger, mapper), IPositionRepository
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all the positions from the data source.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <returns>Collection of positions if any exist, otherwise an empty collection.</returns>
        public async Task<IList<ReturnType>> GetAll<ReturnType>()
        {
            Logger?.LogInformation("Begin getting all the positions...");

            IList<ReturnType> positions = [];

            try
            {
                positions = await GetAsync<ReturnType>();
            } 
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get all the positions");
                throw;
            }

            Logger?.LogInformation("Completed getting all the positions - found: {positionsCount}.", positions.Count);

            return positions;
        }

        /// <summary>
        /// Retrieves the position with the specified code.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="code">Code to get the position for.</param>
        /// <returns>Position if one exists for the code, otherwise null.</returns>
        public async Task<ReturnType?> GetByCode<ReturnType>(string code)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(code, nameof(code));

            Logger?.LogInformation("Begin getting position for code '{code}'...", code);

            ReturnType? position = default;

            try
            {
                position = await GetOneAsync<ReturnType>(g => g.Code.Equals(code));
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get position for code '{code}'.", code);
                throw;
            }

            Logger?.LogInformation("Completed getting position for code '{code}' - found: {foundStatus}.", code, position != null);

            return position;
        }

        /// <summary>
        /// Saves the passed position in the data source.
        /// </summary>
        /// <param name="positionToSave">Position to be saved.</param>
        public async Task Save(Position positionToSave)
        {
            ArgumentNullException.ThrowIfNull(positionToSave, nameof(positionToSave));

            Logger?.LogInformation("Begin saving position with id '{id}'...", positionToSave.Id);

            try
            {
                if (positionToSave.Id <= 0)
                {
                    await InsertAsync(positionToSave);
                }
                else
                {
                    await UpdateAsync(positionToSave);
                }
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save position with id '{id}'.", positionToSave.Id);
                throw;
            }

            Logger?.LogInformation("Completed saving position with id '{id}'.", positionToSave.Id);
        }

        #endregion
    }
}
