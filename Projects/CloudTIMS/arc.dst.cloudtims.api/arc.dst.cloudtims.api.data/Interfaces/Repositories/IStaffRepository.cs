namespace Arc.Dst.CloudTims.Api.Data.Interfaces.Repositories
{
    public interface IStaffRepository
    {
        #region Methods

        /// <summary>
        /// Retrieves a staff member by their email address.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the staff results back as.</typeparam>
        /// <param name="emailAddress">Email address of the staff member to get staff with.</param>
        /// <returns>Staff members that have the specified email address, or empty collection if none exist.</returns>
        Task<IList<ReturnType>> GetByEmailAddress<ReturnType>(string emailAddress);

        /// <summary>
        /// Retrieves the staff with the specified id.
        /// </summary>
        /// <typeparam name="ReturnType">Type to return the results as.</typeparam>
        /// <param name="id">Unique identifier of the staff to get.</param>
        /// <returns>Staff if the id exists, otherwise null.</returns>
        Task<ReturnType?> GetByIdAsync<ReturnType>(object id);

        #endregion
    }
}
