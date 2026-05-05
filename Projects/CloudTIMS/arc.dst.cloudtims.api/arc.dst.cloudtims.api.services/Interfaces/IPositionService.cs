using Arc.Dst.CloudTims.Api.Services.Models;

namespace Arc.Dst.CloudTims.Api.Services.Interfaces
{
    public interface IPositionService
    {
        #region Methods

        /// <summary>
        /// Retrieves all of the positions currently in the system.
        /// </summary>
        /// <returns>Collection of positions if any exist, otherwise an empty collection.</returns>
        Task<IList<Position>> GetAll();

        /// <summary>
        /// Retrieves the position with the specified code.
        /// </summary>
        /// <param name="code">Code to get the position with.</param>
        /// <returns>Position if one exists for the code, otherwise null.</returns>
        Task<Position?> GetByCode(string code);

        /// <summary>
        /// Saves the position.
        /// </summary>
        /// <param name="positionToSave">Details of the position to be saved.</param>
        Task Save(Position positionToSave);

        #endregion
    }
}
