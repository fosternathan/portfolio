using System.Reflection.Metadata.Ecma335;
using Arc.Dst.CloudTims.Api.Data.Entities;

namespace Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories
{
    public interface IDocumentTypeRepository
    {
        #region Methods
        
        /// <summary>
        /// Retrieves all of the document types in the system.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <returns>Collection of document types if any exist, otherwise an empty collection.</returns>
        Task<IList<ReturnType>> GetAll<ReturnType>();

        /// <summary>
        /// Retrieves the document type with the specified id.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="id">Unique identifier of the document type to get.</param>
        /// <returns>Document type if id exists, otherwise null.</returns>
        Task<ReturnType?> GetByIdAsync<ReturnType>(object id);

        /// <summary>
        /// Retrieves the document type with the specified name.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="name">Name of the document type to get.</param>
        /// <returns>Document type if one exists for the name, otherwise null.</returns>
        Task<ReturnType?> GetByName<ReturnType>(string name);

        /// <summary>
        /// Saves the passed document type in the data source.
        /// </summary>
        /// <param name="documentTypeToSave">Document type to be saved.</param>
        Task Save(DocumentType documentTypeToSave);

        #endregion
    }
}
