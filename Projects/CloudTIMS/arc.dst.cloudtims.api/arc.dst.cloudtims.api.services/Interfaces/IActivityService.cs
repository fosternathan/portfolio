using Arc.Dst.CloudTims.Api.Services.Models;

namespace Arc.Dst.CloudTims.Api.Services.Interfaces
{
    public interface IActivityService
    {
        #region Methods

        /// <summary>
        /// Retrieves all the activities in the system.
        /// </summary>
        /// <returns>Collection of activities if any exist, otherwise an empty collection.</returns>
        Task<IList<Activity>> GetAll();

        /// <summary>
        /// Retrieves the activity for the specified code and name.
        /// </summary>
        /// <param name="code">Code to get the activity with.</param>
        /// <param name="name">Name to get the activity with.</param>
        /// <returns>Activity if one exists for the code and name, otherwise null.</returns>
        Task<Activity?> GetByCodeAndName(string code, string name);

        /// <summary>
        /// Saves the passed activity.
        /// </summary>
        /// <param name="activityToSave">Activity details to be saved.</param>
        Task Save(Activity activityToSave);

        #endregion
    }
}
