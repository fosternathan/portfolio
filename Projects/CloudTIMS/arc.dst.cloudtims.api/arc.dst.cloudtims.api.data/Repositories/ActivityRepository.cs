using Arc.Dst.CloudTims.Api.Data.Entities;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using AutoMapper;
using Common.Data.GenericRepository;
using Common.Data.GenericRepository.Abstractions;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Data.Repositories
{
    public class ActivityRepository(IDataContext dataContext, ILogger<ActivityRepository> logger, IMapper mapper)
        : GenericRepository<Activity>(dataContext, logger, mapper), IActivityRepository
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all of the activities from the data source.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <returns>Collection of activities if any exist, otherwise an empty collection.</returns>
        public async Task<IList<ReturnType>> GetAll<ReturnType>()
        {
            Logger?.LogInformation("Begin getting activities...");

            IList<ReturnType> activities = [];

            try
            {
                activities = await GetAsync<ReturnType>();
            } 
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to retrieve activities.");
                throw;
            }

            Logger?.LogInformation("Completed getting activities - found: {activitiesCount}.", activities.Count);

            return activities;
        }

        /// <summary>
        /// Retrieves the activity with the specified code and name.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="code">Code of the activity to retrieve.</param>
        /// <param name="name">Name of the activity to retrieve.</param>
        /// <returns></returns>
        public async Task<ReturnType?> GetByCodeAndName<ReturnType>(string code, string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(code, nameof(code));
            ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));

            Logger?.LogInformation("Begin getting activity for code '{code}' and name '{name}'...", code, name);

            ReturnType? activity = default;

            try
            {
                activity = await GetOneAsync<ReturnType>(g => g.Code.Equals(code) && g.Name.Equals(name));
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get activity for code '{code}' and name '{name}'.", code, name);
                throw;
            }

            Logger?.LogInformation("Completed getting activity for code '{code}' and name '{name}' - found: {foundStatus}.", code, name, activity != null);

            return activity;
        }

        /// <summary>
        /// Saves the activity in the data source.
        /// </summary>
        /// <param name="activityToSave">Activity to be saved.</param>
        public async Task Save(Activity activityToSave)
        {
            ArgumentNullException.ThrowIfNull(activityToSave, nameof(activityToSave));

            Logger?.LogInformation("Begin saving activity with id '{id}'...", activityToSave.Id);

            try
            {
                if (activityToSave.Id <= 0)
                {
                    await InsertAsync(activityToSave);
                }
                else
                {
                    await UpdateAsync(activityToSave);
                }
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Unable to save activitiy with id '{id}'.", activityToSave.Id);
                throw;
            }

            Logger?.LogInformation("Completed saving activity with id '{id}'.", activityToSave.Id);
        }

        #endregion
    }
}
