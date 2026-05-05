using System.Reflection.Metadata.Ecma335;
using Arc.Dst.CloudTims.Api.Data.Entities;

namespace Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories
{
    public interface IActivityRepository
    {
        #region Methods

        /// <summary>
        /// Retrieves all of the activities from the data source.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <returns>Collection of activities if any exist, otherwise an empty collection.</returns>
        Task<IList<ReturnType>> GetAll<ReturnType>();

        /// <summary>
        /// Retrieves the activity with the specified code and name.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="code">Code of the activity to retrieve.</param>
        /// <param name="name">Name of the activity to retrieve.</param>
        /// <returns></returns>
        Task<ReturnType?> GetByCodeAndName<ReturnType>(string code, string name);

        /// <summary>
        /// Retrieves the activity with the specified id.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="id">Unique identifier of the activity to get.</param>
        /// <returns>Activity if the id exists, otherwise null.</returns>
        Task<ReturnType?> GetByIdAsync<ReturnType>(object id);

        /// <summary>
        /// Saves the activity in the data source.
        /// </summary>
        /// <param name="activityToSave">Activity to be saved.</param>
        Task Save(Activity activityToSave);

        #endregion
    }
}
