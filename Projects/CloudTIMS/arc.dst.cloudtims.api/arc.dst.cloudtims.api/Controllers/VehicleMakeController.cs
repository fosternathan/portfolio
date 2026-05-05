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
    public class VehicleMakeController(ILogger<VehicleMakeController> logger, IVehicleMakeService service)
        : BaseController<IVehicleMakeService>(logger, service)
    {
        #region Public Methods

        [HttpGet]
        [ProducesResponseType(typeof(IList<VehicleMake>), 200)]
        [ProducesResponseType(typeof(string), 417)]
        public async Task<IActionResult> GetAll()
        {
            Logger?.LogInformation("Begin getting all vehicle makes...");

            IList<VehicleMake> vehicleMakes;

            try
            {
                vehicleMakes = await Service.GetAll();
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Unable to retrieve vehicle makes.");
                return Problem("Unable to retrieve vehicle makes.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed getting all vehicle makes - found {vehicleMakeCount} vehicle makes.", vehicleMakes.Count);

            return Ok(vehicleMakes);
        }

        [HttpGet("{name}")]
        [ProducesResponseType(typeof(VehicleMake), 200)]
        [ProducesResponseType(typeof(string), 417)]
        public async Task<IActionResult> GetByName(string name)
        {
            Logger?.LogInformation("Begin getting vehicle make with name '{name}'...", name);

            VehicleMake? vehicleMake = null;

            try
            {
                vehicleMake = await Service.GetByName(name);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get vehicle make with name '{name}'.", name);
                return Problem($"Unable to get vehicle make with name '{name}'.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed getting vehicle make with name '{name}' - found: {foundStatus}.", name, vehicleMake != null);

            return Ok(vehicleMake);
        }

        [HttpPost]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(typeof(string), 417)]
        [ProducesResponseType(typeof(string), 422)]
        public async Task<IActionResult> Save(VehicleMake vehicleMakeToSave)
        {
            if(vehicleMakeToSave == null || !ModelState.IsValid)
            {
                return UnprocessableEntity(ModelState);
            }

            Logger?.LogInformation("Begin saving vehicle make with id '{id}'...", vehicleMakeToSave.Id);

            try
            {
                await Service.Save(vehicleMakeToSave);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save vehicle make with id '{id}'.", vehicleMakeToSave.Id); 
                return Problem("Unable to save vehicle make.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed saving vehicle make with id '{id}'.", vehicleMakeToSave.Id);

            return Ok();
        }

        #endregion
    }
}
