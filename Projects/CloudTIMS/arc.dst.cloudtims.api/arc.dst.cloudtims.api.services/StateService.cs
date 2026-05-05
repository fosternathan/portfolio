using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Base;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Services
{
    public class StateService(ILogger<StateService> logger, ICloudTimsUnitOfWork unitOfWork, ISecurityService securityService, IMapper mapper) 
        : RepositoryServiceBase(logger, unitOfWork, securityService, mapper), IStateService
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all of the states currently in the system.
        /// </summary>
        /// <returns>Collection of states if any exist, otherwise an empty collection.</returns>
        public async Task<IList<State>> GetAll()
        {
            Logger?.LogInformation("Begin getting all states.");

            IList<State> states = [];

            try
            {
                states = await UnitOfWork.GetRepository<IStateRepository>().GetAll<State>();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to retrieve states.");
                throw;
            }

            Logger?.LogInformation("Completed getting all states - found {stateCount}.", states.Count);

            return states;
        }
        
        /// <summary>
        /// Saves the passed state in the data source.
        /// </summary>
        /// <param name="state">State to be saved.</param>
        public async Task Save(State state)
        {
            ArgumentNullException.ThrowIfNull(state, nameof(state));

            Logger?.LogInformation("Begin saving state with id '{id}'...", state.Id);

            try
            {
                await UnitOfWork.GetRepository<IStateRepository>().Save(Mapper.Map<Data.Entities.State>(state), LoggedInUser?.UserName ?? "unknown");
                await UnitOfWork.SaveChangesAsync();
            } 
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save state with id '{id}'.", state.Id);
                throw;
            }

            Logger?.LogInformation("Completed saving state with id '{id}'.", state.Id);
        }

        #endregion
    }
}
