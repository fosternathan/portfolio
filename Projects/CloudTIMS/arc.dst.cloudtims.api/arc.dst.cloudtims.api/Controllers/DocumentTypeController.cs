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
    public class DocumentTypeController(ILogger<DocumentTypeController> logger, IDocumentTypeService service)
        : BaseController<IDocumentTypeService>(logger, service)
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all the document types currently in the system.
        /// </summary>
        /// <returns>Status of retrieval with collection of any existing document types.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IList<DocumentType>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(string), (int)HttpStatusCode.ExpectationFailed)]
        public async Task<IActionResult> GetAll()
        {
            Logger?.LogInformation("Begin getting all document types...");

            IList<DocumentType> documentTypes = [];

            try
            {
                documentTypes = await Service.GetAll();
            } 
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to retrieve document types.");
                return Problem("Unable to retrieve document types.", null, StatusCodes.Status417ExpectationFailed);
            }

            Logger?.LogInformation("Completed getting all document types - found {documentTypeCount} document types.", documentTypes.Count);

            return Ok(documentTypes);
        }

        /// <summary>
        /// Saves the passed document type.
        /// </summary>
        /// <param name="documentType">Document type to be saved in the data source.</param>
        /// <returns>Status of the save.</returns>
        [HttpPost]
        [ProducesResponseType(typeof(string), 200)]
        [ProducesResponseType(typeof(string), 417)]
        [ProducesResponseType(typeof(string), 422)]
        public async Task<IActionResult> Save(DocumentType documentType)
        {
            if (documentType == null || !ModelState.IsValid)
            {
                return UnprocessableEntity(ModelState);
            }

            Logger?.LogInformation("Begin saving document type with id '{id}'...", documentType.Id);

            try
            {
                await Service.Save(documentType);

                Logger?.LogInformation("Completed saving document type with id '{id}'...", documentType.Id);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save document type.");
                return Problem("Unable to save document type.", null, StatusCodes.Status417ExpectationFailed);
            }

            return Ok();
        }

        #endregion
    }
}
