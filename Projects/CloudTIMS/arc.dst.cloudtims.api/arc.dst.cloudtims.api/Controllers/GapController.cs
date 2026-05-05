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
    public class GapController(ILogger<GapController> logger, IGapService gapService)
        : BaseController<IGapService>(logger, gapService)
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all of the GAPs in the system.
        /// </summary>
        /// <returns>Status code result with the GAPs if any exist.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IList<Gap>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.ExpectationFailed)]
        public async Task<IActionResult> GetAll()
        {
            Logger?.LogInformation("Begin getting all gaps...");

            IList<Gap> gaps = [];

            try
            {
                gaps = await Service.GetAll();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to retrieve all gaps.");
                return Problem("Unable to get gaps.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed getting all gaps - found {gapCount}.", gaps.Count);

            return Ok(gaps);
        }

        /// <summary>
        /// Retrieves all the gaps with the specified group.
        /// </summary>
        /// <param name="groupId">Identifier of the group to get gaps for.</param>
        /// <returns>Status code result with the gaps if any exist for the group.</returns>
        [HttpGet("{groupId}")]
        [ProducesResponseType(typeof(IList<Gap>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.ExpectationFailed)]
        public async Task<IActionResult> GetByGroup(int groupId)
        {
            if (groupId <= 0)
                return Problem("Group id must be greater than 0.", null, StatusCodes.Status400BadRequest);

            Logger?.LogInformation("Begin getting gaps by group id '{groupId}'...", groupId);

            IList<Gap> gaps = [];

            try
            {
                gaps = await Service.GetByGroup(groupId);
            } 
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get gaps by group id '{groupId}'.", groupId);
                return Problem($"Unable to get gaps for group id '{groupId}'.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed getting gaps by group id '{groupId}' - found: {gapsCount}.", groupId, gaps.Count);

            return Ok(gaps);
        }

        /// <summary>
        /// Retrieves the gaps by the specified group and activity.
        /// </summary>
        /// <param name="groupId">Identifier of the group to get gaps with.</param>
        /// <param name="activityId">Identifier of the activity to get gaps with.</param>
        /// <returns>Status code results with gaps if any exist.</returns>
        [HttpGet("{groupId}/{activityId}")]
        [ProducesResponseType(typeof(IList<Gap>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.ExpectationFailed)]
        public async Task<IActionResult> GetByGroupAndActivity(int groupId, int? activityId)
        {
            if (groupId <= 0)
                return Problem("Group id must be greater than 0.", null, StatusCodes.Status400BadRequest); 
            if (activityId <= 0)
                return Problem("Activity id must be greater than 0.", null, StatusCodes.Status400BadRequest);

            Logger?.LogInformation("Begin getting gaps with group id '{groupId}' and activity id '{activityId}'...", groupId, activityId ?? -1);

            IList<Gap> gaps = [];

            try
            {
                gaps = await Service.GetByGroupAndActivity(groupId, activityId);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get gaps with group id '{groupId}' and activity id '{activityId}'.", groupId, activityId ?? -1);
                return Problem($"Unable to get gaps with group id '{groupId}' and activity id '{activityId ?? -1}'.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed getting gaps with group id '{groupId}' and activity id '{activityId}' - found: {gapCount}.", groupId, activityId ?? -1, gaps.Count);

            return Ok(gaps);
        }

        /// <summary>
        /// Retrieves the Gap with the specified group, activity and position.
        /// </summary>
        /// <param name="groupId">Identifier of the group to get the gap with.</param>
        /// <param name="activityId">Identifier of the activity to get the gap with.</param>
        /// <param name="positionId">Identifier of the position to get the gap with.</param>
        /// <returns>Status code results with Gap if exists for criteria.</returns>
        [HttpGet("{groupId}/{activityId}/{positionId}")]
        [ProducesResponseType(typeof(IList<Gap>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.ExpectationFailed)]
        public async Task<IActionResult> GetByGroupActivityAndPosition(int groupId, int? activityId, int positionId)
        {
            if (groupId <= 0)
                return Problem("Group id must be greater than 0.", null, StatusCodes.Status400BadRequest);
            if (activityId != null && activityId <= 0)
                return Problem("Activity id must be greater than 0.", null, StatusCodes.Status400BadRequest);
            if (positionId <= 0)
                return Problem("Position id must be greater than 0.", null, StatusCodes.Status400BadRequest);

            Logger?.LogInformation("Begin getting gap with group id '{groupId}', activity id '{activityId}' and position id '{positionId}'...", groupId, activityId ?? -1, positionId);

            Gap? gap = null;

            try
            {
                gap = await Service.GetByGroupActivityAndPosition(groupId, activityId, positionId);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get gap with group id '{groupId}', activity id '{activityId}' and position id '{positionId}'.", groupId,
                activityId ?? -1, positionId);
                return Problem($"Unable to get gap with group id '{groupId}', activity id '{activityId ?? -1}' and position id '{positionId}'.", null, 
                    StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed getting gap with group id '{groupId}', activity id '{activityId}' and position id '{positionId} - found: {foundStatus}'.", groupId, 
                activityId ?? -1, positionId, gap != null);

            return Ok(gap);
        }

        /// <summary>
        /// Saves the passed gap.
        /// </summary>
        /// <param name="gapToSave">Details of the gap to be saved.</param>
        /// <returns>Status code results of the save.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(IList<VehicleModel>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.UnprocessableEntity)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.ExpectationFailed)]
        public async Task<IActionResult> Save(Gap gapToSave)
        {
            if (gapToSave == null || !ModelState.IsValid)
                return UnprocessableEntity(ModelState);

            Logger?.LogInformation("Begin saving gap with id '{id}'...", gapToSave.Id);

            try
            {
                await Service.Save(gapToSave);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save gap with id '{id}'.", gapToSave.Id);
                return Problem("Unable to save gap.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed saving gap with id '{id}'.", gapToSave.Id);

            return Ok();    
        }

        #endregion
    }
}
