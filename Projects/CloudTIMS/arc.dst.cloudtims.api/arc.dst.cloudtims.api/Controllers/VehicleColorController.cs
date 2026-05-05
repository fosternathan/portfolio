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
    public class VehicleColorController(ILogger<VehicleColorController> logger, IVehicleColorService service)
        : BaseController<IVehicleColorService>(logger, service)
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all of the vehicle colors.
        /// </summary>
        /// <returns>Status of retrieval of all the vehicle colors with the results.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IList<VehicleColor>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.ExpectationFailed)]
        public async Task<IActionResult> GetAll()
        {
            Logger?.LogInformation("Begin getting all vehicle colors...");

            IList<VehicleColor> vehicleColors = [];

            try
            {
                vehicleColors = await Service.GetAll();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get all vehicle colors.");
                return Problem("Unable to retrieve vehicle colors.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed getting all vehicle colors - found: {foundCount}.", vehicleColors.Count);

            return Ok(vehicleColors);
        }

        /// <summary>
        /// Retrieves a vehicle color for the specified code and name.
        /// </summary>
        /// <param name="code">Code to get the vehicle color with.</param>
        /// <param name="name">Name to get the vehicle color with.</param>
        /// <returns>Status code with the vehicle color if found.</returns>
        [HttpGet("{code}/{name}")]
        [ProducesResponseType(typeof(IList<VehicleColor>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.ExpectationFailed)]
        public async Task<IActionResult> GetByCodeAndName(string code, string name)
        {            
            if(string.IsNullOrWhiteSpace(code))
                return Problem("Code is required.", null, StatusCodes.Status400BadRequest);
            if (string.IsNullOrWhiteSpace(name))
                return Problem("Name is required.", null, StatusCodes.Status400BadRequest);

            Logger?.LogInformation("Begin getting vehicle color by code '{code}' and name '{name}'...", code, name);

            VehicleColor? vehicleColor = null;

            try
            {
                vehicleColor = await Service.GetByCodeAndName(code, name);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get vehicle color with code '{code}' and name '{name}'.", code, name);
                return Problem("Unable to get vehicle color.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed getting vehicle color by code '{code}' and namd '{name}' - found: {foundStatus}.", code, name, vehicleColor != null);

            return Ok(vehicleColor);
        }

        /// <summary>
        /// Saves the passed vehicle color.
        /// </summary>
        /// <param name="vehicleColorToSave">Details of the vehicle color to be saved.</param>
        /// <returns>Status code results of the save</returns>
        [HttpPost]
        [ProducesResponseType(typeof(IList<VehicleColor>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.UnprocessableEntity)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.ExpectationFailed)]
        public async Task<IActionResult> Save(VehicleColor vehicleColorToSave)
        {
            if(vehicleColorToSave == null || !ModelState.IsValid)
            {
                return UnprocessableEntity(ModelState);
            }

            Logger?.LogInformation("Begin saving vehicle color with id '{id}'...", vehicleColorToSave.Id);

            try
            {
                await Service.Save(vehicleColorToSave);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save vehicle color with id '{id}'.", vehicleColorToSave.Id);
                return Problem("Unable to save vehicle color.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed saving vehicle color with id '{id}'.", vehicleColorToSave.Id);

            return Ok();
        }

        #endregion
    }
}
