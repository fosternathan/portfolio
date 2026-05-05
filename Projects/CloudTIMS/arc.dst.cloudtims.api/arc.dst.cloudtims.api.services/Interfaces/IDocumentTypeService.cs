using Arc.Dst.CloudTims.Api.Services.Models;

namespace Arc.Dst.CloudTims.Api.Services.Interfaces
{
    public interface IDocumentTypeService
    {
        #region Methods

        /// <summary>
        /// Retrieves all the document types in the system.
        /// </summary>
        /// <returns>Collection of document types if any exist in the system, otherwise an empty collection.</returns>
        Task<IList<DocumentType>> GetAll();

        /// <summary>
        /// Saves the document type in the data source.
        /// </summary>
        /// <param name="documentToSave">Document type to save.</param>
        Task Save(DocumentType documentToSave);

        #endregion
    }
}
