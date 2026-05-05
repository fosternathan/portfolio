using Arc.Dst.CloudTims.Api.Data.Interfaces;
using Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories;
using Arc.Dst.CloudTims.Api.Services.Authentication.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Base;
using Arc.Dst.CloudTims.Api.Services.Exceptions;
using Arc.Dst.CloudTims.Api.Services.Interfaces;
using Arc.Dst.CloudTims.Api.Services.Models;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace Arc.Dst.CloudTims.Api.Services
{
    public class ActivityService(ILogger<ActivityService> logger, ICloudTimsUnitOfWork unitOfWork, ISecurityService securityService, IMapper mapper)
        : RepositoryServiceBase(logger, unitOfWork, securityService, mapper), IActivityService
    {
        #region Public Methods

        /// <summary>
        /// Retrieves all the activities in the system.
        /// </summary>
        /// <returns>Collection of activities if any exist, otherwise an empty collection.</returns>
        public async Task<IList<Activity>> GetAll()
        {
            Logger?.LogInformation("Begin getting all activities...");

            IList<Activity> activities = [];

            try
            {
                activities = await UnitOfWork.GetRepository<IActivityRepository>().GetAll<Activity>();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get all activities.");
                throw;
            }

            Logger?.LogInformation("Completed getting all activities.");

            return activities;
        }

        /// <summary>
        /// Retrieves the activity for the specified code and name.
        /// </summary>
        /// <param name="code">Code to get the activity with.</param>
        /// <param name="name">Name to get the activity with.</param>
        /// <returns>Activity if one exists for the code and name, otherwise null.</returns>
        public async Task<Activity?> GetByCodeAndName(string code, string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(code, nameof(code));
            ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));

            Logger?.LogInformation("Begin getting activity by code '{code}' and name '{name}'...", code, name);

            Activity? result = null;

            try
            {
                result = await UnitOfWork.GetRepository<IActivityRepository>().GetByCodeAndName<Activity>(code, name);
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to get activity by code '{code}' and name '{name}'.", code, name);
                throw;
            }

            Logger?.LogInformation("Completed getting activity by code '{code}' and name '{name}'; - found: {foundStatus}.", code, name,
                result == null);

            return result;
        }

        /// <summary>
        /// Saves the passed activity.
        /// </summary>
        /// <param name="activityToSave">Activity details to be saved.</param>
        public async Task Save(Activity activityToSave)
        {
            ArgumentNullException.ThrowIfNull(activityToSave, nameof(activityToSave));
            ExistsAlreadyException.ThrowIfExists(() => CheckIfExists(activityToSave.Code, activityToSave.Name),
                nameof(Activity), new Dictionary<string, string> {
                    { nameof(Activity.Code), activityToSave.Code },
                    { nameof(Activity.Name), activityToSave.Name }
            });

            Logger?.LogInformation("Begin saving activity with id '{id}'...", activityToSave.Id);

            try
            {
                await UnitOfWork.GetRepository<IActivityRepository>().Save(Mapper.Map<Data.Entities.Activity>(activityToSave));
                await UnitOfWork.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                Logger?.LogError(ex, "Unable to save activity with id '{id}'.", activityToSave.Id);
            }

            Logger?.LogInformation("Completed saving activity with id '{id}'.", activityToSave.Id);
        }

        #endregion

        #region Internal Methods

        internal async Task<bool> CheckIfExists(string code, string name)
        {
            Activity? activity = await GetByCodeAndName(code, name);

            return activity != null;
        }

        #endregion
    }
}
