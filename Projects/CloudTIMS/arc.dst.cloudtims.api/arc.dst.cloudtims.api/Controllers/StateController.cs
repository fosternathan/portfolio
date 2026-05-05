using Arc.Dst.CloudTims.Api.Controllers.Base;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Arc.Dst.CloudTims.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class StateController(ILogger<StateController> logger, IStateService stateService) 
        : BaseController<IStateService>(logger, stateService)
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all the states that exist in the system.
        /// </summary>
        /// <returns>Collection of states that currently exist or status if an error occurs.</returns>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            Logger?.LogInformation("Begin getting all states...");

            IList<State> states = [];

            try
            {
                states = await Service.GetAll();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to retrieve states.");
                return Problem("Unable to retrieve states.",null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed getting all states - found {stateCount}.", states.Count);

            return Ok(states);
        }

        /// <summary>
        /// Saves the passed state.
        /// </summary>
        /// <param name="state">State details to be saved.</param>
        /// <returns>Status of save.</returns>
        [HttpPost]
        public async Task<IActionResult> Save(State state)
        {
            if(state == null || !ModelState.IsValid)
            {
                return UnprocessableEntity(ModelState);
            }

            Logger?.LogInformation("Begin saving state with id '{stateId}'...", state.Id);

            try
            {
                await Service.Save(state);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save state with id '{stateId}'.", state.Id);
                return Problem("Unable to save state.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completd saving state with id '{stateId}'.", state.Id);

            return Ok();
        }

        #endregion
    }
}
