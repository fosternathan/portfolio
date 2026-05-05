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
    public class GroupController(ILogger<GroupController> logger, IGroupService groupService)
        : BaseController<IGroupService>(logger, groupService)
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all of the groups.
        /// </summary>
        /// <returns>Status code result with any groups that exist in the system.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IList<Group>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.ExpectationFailed)]
        public async Task<IActionResult> GetAll()
        {
            Logger?.LogInformation("Begin getting all groups...");

            IList<Group> groups = [];

            try
            {
                groups = await Service.GetAll();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get groups.");
                return Problem("Unable to get groups.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed getting all groups - found: {groupCount}.", groups.Count);

            return Ok(groups);
        }

        /// <summary>
        /// Retrieves the group with the specified code.
        /// </summary>
        /// <param name="code">Code to get the group with.</param>
        /// <returns>Status code results with the group if the code exists.</returns>
        [HttpGet("{code}")]
        [ProducesResponseType(typeof(IList<Group>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.ExpectationFailed)]
        public async Task<IActionResult> GetByCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return Problem("Code is required to get group by code.", null, StatusCodes.Status400BadRequest);

            Logger?.LogInformation("Begin getting group with code '{code}'...", code);

            Group? group = null;

            try
            {
                group = await Service.GetByCode(code);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get group with code '{code}'.", code);
                return Problem($"Unable to get group with code '{code}'.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed getting group with code '{code}' - found: {foundStatus}.", code, group != null);

            return Ok(group);
        }

        /// <summary>
        /// Saves the passed group.
        /// </summary>
        /// <param name="groupToSave">Details of the group to be saved.</param>
        /// <returns>Status code result of the save.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(typeof(string), 417)]
        [ProducesResponseType(typeof(string), 422)]
        public async Task<IActionResult> Save(Group groupToSave)
        {
            if (groupToSave == null || !ModelState.IsValid)
                return UnprocessableEntity(ModelState);

            Logger?.LogInformation("Begin saving group with id '{id}'...", groupToSave.Id);

            try
            {
                await Service.Save(groupToSave);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save group with id '{id}'.", groupToSave.Id);
                return Problem("Unable to save group.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed saving group with id '{id}'.", groupToSave.Id);

            return Ok();
        }

        #endregion
    }
}
