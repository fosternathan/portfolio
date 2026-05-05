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
    public class ActivityController(ILogger<ActivityController> logger, IActivityService activityService)
        : BaseController<IActivityService>(logger, activityService)
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all of the activities.
        /// </summary>
        /// <returns>Status code result with activities if any exist.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IList<Activity>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.ExpectationFailed)]
        public async Task<IActionResult> GetAll()
        {
            Logger?.LogInformation("Begin getting all activities...");

            IList<Activity> activities = [];

            try
            {
                activities = await Service.GetAll();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to retrieve activities.");
                return Problem("Unable to retrieve activities.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed getting all activities - found: {activitiesCount}.", activities.Count);

            return Ok(activities);
        }

        /// <summary>
        /// Retrieves the activity by its code and name.
        /// </summary>
        /// <param name="code">Code to get the activity with.</param>
        /// <param name="name">Name to get the activity with.</param>
        /// <returns>Status code result with Activity if one exists for the code and name.</returns>
        [HttpGet("{code}/{name}")]
        [ProducesResponseType(typeof(IList<DocumentType>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.ExpectationFailed)]
        public async Task<IActionResult> GetByCodeAndName(string code, string name)
        {
            if (string.IsNullOrWhiteSpace(code))
                return Problem("Code is required to get by code and name.", null, StatusCodes.Status400BadRequest); 
            if (string.IsNullOrWhiteSpace(name))
                return Problem("Name is required to get by code and name.", null, StatusCodes.Status400BadRequest);

            Logger?.LogInformation("Begin getting activity with code '{code}' and name '{name}'...", code, name);

            Activity? activity = null;

            try
            {
                activity = await Service.GetByCodeAndName(code, name);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get activity with code '{code}' and name '{name}'.", code, name);
                return Problem($"Unable to retrieve activity with code '{code}' and name '{name}'.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed getting activity with '{code}' and name '{name}' - found: {foundStatus}.", code, name, activity != null);

            return Ok(activity);
        }

        /// <summary>
        /// Saves the passed activity.
        /// </summary>
        /// <param name="activityToSave">Details of the activity to be saved.</param>
        /// <returns>Status code result of the save.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(typeof(string), 417)]
        [ProducesResponseType(typeof(string), 422)]
        public async Task<IActionResult> Save(Activity activityToSave)
        {
            if (activityToSave == null || !ModelState.IsValid)
                return UnprocessableEntity(ModelState);

            Logger?.LogInformation("Begin saving activity with id '{id}'...", activityToSave.Id);

            try
            { 
                await Service.Save(activityToSave);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save activity with id '{id}'.", activityToSave.Id);
                return Problem("Unable to save activity.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed saving activity with id '{id}'.", activityToSave.Id);

            return Ok();
        }

        #endregion
    }
}
