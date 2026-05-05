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
    public class VehicleModelController(ILogger<VehicleModelController> logger, IVehicleModelService vehicleModelService)
        : BaseController<IVehicleModelService>(logger, vehicleModelService)
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all the vehicle models from the system.
        /// </summary>
        /// <returns>Status code result with the vehicle models if any exist.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IList<VehicleModel>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.ExpectationFailed)]
        public async Task<IActionResult> GetAll()
        {
            Logger?.LogInformation("Begin getting all the vehicle models...");

            IList<VehicleModel> vehicleModels = [];

            try
            {
                vehicleModels = await Service.GetAll();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to retrieve vehicle models.");
                return Problem("Unable to retrieve vehicle models.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed getting all the vehicle models - found {foundCount}.", vehicleModels.Count);

            return Ok(vehicleModels);
        }

        /// <summary>
        /// Retrieves a vehicle model for the specified name and make id.
        /// </summary>
        /// <param name="name">Name of the vehicle model to get.</param>
        /// <param name="makeId">Identifier of the make of the vehicle model to get.</param>
        /// <returns>Status code result with vehicle model if one exists.</returns>
        [HttpGet("{name}/{makeId}")]
        [ProducesResponseType(typeof(IList<VehicleModel>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.ExpectationFailed)]
        public async Task<IActionResult> GetByNameAndMake(string name, int makeId)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Problem("Name is required.", null, StatusCodes.Status400BadRequest);
            if (makeId <= 0)
                return Problem("Make id must be greater than 0.", null, StatusCodes.Status400BadRequest);

            Logger?.LogInformation("Begin getting vehicle model with name '{name}' and make '{makeId}'...", name, makeId);

            VehicleModel? vehicleModel = null;

            try
            {
                vehicleModel = await Service.GetByNameAndMake(name, makeId);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get vehicle model with name '{name}' and make '{makeId}'.", name, makeId);
                return Problem("Unable to retrieve vehicle model.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed getting vehicle model with name '{name}' and make '{makeId}' - found: {foundStatus}.", name, makeId, vehicleModel != null);

            return Ok(vehicleModel);
        }

        /// <summary>
        /// Saves the vehicle model.
        /// </summary>
        /// <param name="vehicleModelToSave">Details of the vehicle model to be saved.</param>
        /// <returns>Status code results.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(IList<VehicleModel>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.UnprocessableEntity)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.ExpectationFailed)]
        public async Task<IActionResult> Save(VehicleModel vehicleModelToSave)
        {
            if (vehicleModelToSave == null || !ModelState.IsValid)
            {
                return UnprocessableEntity(ModelState);                
            }

            Logger?.LogInformation("Begin saving vehicle model with id '{id}'...", vehicleModelToSave.Id);

            try
            {
                await Service.Save(vehicleModelToSave);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save vehicle model with id '{id}'.", vehicleModelToSave.Id);
                return Problem("Unable to save vehicle model.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed saving vehicle model with id '{id}'.", vehicleModelToSave.Id);

            return Ok();
        }

        #endregion
    }
}
