using Arc.Dst.CloudTims.Api.Data.Entities;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using AutoMapper;
using Common.Data.GenericRepository;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Data.Repositories
{
    public class DocumentTypeRepository(IDataContext dataContext, ILogger<DocumentTypeRepository> logger, IMapper mapper)
        : GenericRepository<DocumentType>(dataContext, logger, mapper), IDocumentTypeRepository
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all of the document types in the system.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <returns>Collection of document types if any exist, otherwise an empty collection.</returns>
        public async Task<IList<ReturnType>> GetAll<ReturnType>()
        {
            Logger?.LogInformation("Begin getting all document types...");

            IList<ReturnType> documentTypes = [];

            try
            {
                documentTypes = await GetAsync<ReturnType>();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get all document types.");
                throw;
            }

            Logger?.LogInformation("Completed getting all document types - found {documentTypesCount} document types.", documentTypes.Count);

            return documentTypes;
        }

        /// <summary>
        /// Retrieves the document type with the specified name.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="name">Name of the document type to get.</param>
        /// <returns>Document type if one exists for the name, otherwise null.</returns>
        public async Task<ReturnType?> GetByName<ReturnType>(string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));

            Logger?.LogInformation("Begin getting document type for name '{name}'...", name);

            ReturnType? documentType = default;

            try
            {
                documentType = await GetOneAsync<ReturnType>(g => g.Name == name);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get document type for name '{name}'.", name);
                throw;
            }

            Logger?.LogInformation("Completed getting document type for name '{name}' - found: {foundStatus}.", name, documentType != null);

            return documentType;
        }

        /// <summary>
        /// Saves the passed document type in the data source.
        /// </summary>
        /// <param name="documentTypeToSave">Document type to be saved.</param>
        public async Task Save(DocumentType documentTypeToSave)
        {
            ArgumentNullException.ThrowIfNull(documentTypeToSave);

            Logger?.LogInformation("Begin saving document type with id '{id}'...", documentTypeToSave.Id);

            try
            {
                if (documentTypeToSave.Id <= 0)
                {
                    await InsertAsync(documentTypeToSave);
                }
                else
                {
                    await UpdateAsync(documentTypeToSave);
                }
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
