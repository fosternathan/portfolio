using Arc.Dst.CloudTims.Api.Data.Entities;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using AutoMapper;
using Common.Data.GenericRepository;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Data.Repositories
{
    /// <summary>
    /// Constructor that accepts the injected components.
    /// </summary>
    /// <param name="logger">Component for recording messages and errors.</param>
    /// <param name="dataContext">Component for accessing the data source.</param>
    /// <param name="mapper">Component for converting from one type to another.</param>
    public class StateRepository(ILogger<StateRepository> logger, IDataContext dataContext, IMapper mapper) 
        : GenericRepository<State>(dataContext, logger, mapper), IStateRepository
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all of the states currently in the system.
        /// </summary>
        /// <typeparam name="ReturnType">Type to returns the states as.</typeparam>
        /// <returns>Collection of states if any exist, otherwise an empty collection.</returns>
        public async Task<IList<ReturnType>> GetAll<ReturnType>()
        {
            Logger?.LogInformation("Begin retrieving all states...");

            IList<ReturnType> states = [];

            try
            {
                states = await GetAsync<ReturnType>();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to retrieve states.");
                throw;
            }

            Logger?.LogInformation("Completed retrieving all states - found: {statesCount}.", states.Count);

            return states;
        }

        /// <summary>
        /// Saves the passed state in the data source.
        /// </summary>
        /// <param name="state">Instance of a state to be saved.</param>
        /// <param name="userName">Name of the user that is performing the save.</param>
        public async Task Save(State state, string userName)
        {
            ArgumentNullException.ThrowIfNull(state, nameof(state));

            Logger?.LogInformation("Begin saving state with id '{stateId}'...", state.Id);

            try
            {
                if(state.Id <= 0)
                {
                    await InsertAsync(state, userName);
                }
                else
                {
                    await UpdateAsync(state, userName);
                }
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save state with id '{stateId}'.", state.Id);
                throw;
            }

            Logger?.LogInformation("Completed saving state with is '{stateId}'.", state.Id);
        }

        #endregion
    }
}
