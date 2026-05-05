using System.Net;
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
    public class PositionController(ILogger<PositionController> logger, IPositionService positionService)
           : BaseController<IPositionService>(logger, positionService)
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all of the positions.
        /// </summary>
        /// <returns>Status code result with the positions if any exist.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IList<Position>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.ExpectationFailed)]
        public async Task<IActionResult> GetAll()
        {
            Logger?.LogInformation("Begin getting all positions...");

            IList<Position> positions = [];

            try
            {
                positions = await Service.GetAll();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get all positions.");
                return Problem("Unable to get positions.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed getting all positions - found {positionsCount}.", positions.Count);

            return Ok(positions);
        }

        /// <summary>
        /// Retrieves the position by the specified code.
        /// </summary>
        /// <param name="code">Code to get the position with.</param>
        /// <returns>Status code result and position if one exists.</returns>
        [HttpGet("{code}")]
        [ProducesResponseType(typeof(IList<Position>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.ExpectationFailed)]
        public async Task<IActionResult> GetByCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return Problem("Code is required to get position by code.", null, StatusCodes.Status400BadRequest);

            Logger?.LogInformation("Begin getting position with code '{code}'...", code);

            Position? position = null;

            try
            {
                position = await Service.GetByCode(code);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get position with code '{code}'.", code);
                return Problem($"Unable to get position with code '{code}'.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed getting position with code '{code}' - found: {foundStatus}.", code, position != null);

            return Ok(position);
        }

        /// <summary>
        /// Saves the passed position.
        /// </summary>
        /// <param name="positionToSave">Details of the position to be saved.</param>
        /// <returns>Status code result of the save.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(typeof(string), 417)]
        [ProducesResponseType(typeof(string), 422)]
        public async Task<IActionResult> Save(Position positionToSave)
        {
            if (positionToSave == null || !ModelState.IsValid)
                return UnprocessableEntity(ModelState);

            Logger?.LogInformation("Begin saving position with id '{id}'...", positionToSave.Id);

            try
            {
                await Service.Save(positionToSave);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save position with id '{id}'.", positionToSave.Id);
                return Problem("Unable to save position.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed saving position with id '{id}'.", positionToSave.Id);

            return Ok();
        }

        #endregion
    }
}
