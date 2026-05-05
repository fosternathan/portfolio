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
    public class DocumentTypeService(ILogger<DocumentTypeService> logger, ICloudTimsUnitOfWork unitOfWork, ISecurityService securityService, IMapper mapper)
        : RepositoryServiceBase(logger, unitOfWork, securityService, mapper), IDocumentTypeService
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all the document types in the system.
        /// </summary>
        /// <returns>Collection of document types if any exist in the system, otherwise an empty collection.</returns>
        public async Task<IList<DocumentType>> GetAll()
        {
            Logger?.LogInformation("Begin getting all document types...");

            IList<DocumentType> documentTypes = [];

            try
            {
                documentTypes = await UnitOfWork.GetRepository<IDocumentTypeRepository>().GetAll<DocumentType>();
                await UnitOfWork.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to retrieve document types.");
                throw;
            }

            return documentTypes;
        }

        /// <summary>
        /// Saves the document type in the data source.
        /// </summary>
        /// <param name="documentToSave">Document type to save.</param>
        public async Task Save(DocumentType documentTypeToSave)
        {
            ArgumentNullException.ThrowIfNull(documentTypeToSave, nameof(documentTypeToSave));

            Logger?.LogInformation("Begin saving document type with id '{id}'...", documentTypeToSave.Id);

            try
            {
                await UnitOfWork.GetRepository<IDocumentTypeRepository>().Save(Mapper.Map<Data.Entities.DocumentType>(documentTypeToSave));
                await UnitOfWork.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save document type with id '{id}'.", documentTypeToSave.Id);
                throw;
            }

            Logger?.LogInformation("Completed saving document type with id '{id}'.", documentTypeToSave.Id);
        }

        #endregion
    }
}
