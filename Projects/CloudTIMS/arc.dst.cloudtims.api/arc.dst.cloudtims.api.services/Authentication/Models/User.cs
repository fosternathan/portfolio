namespace Arc.Dst.CloudTims.Api.Services.Authentication.Models
{
    public class User
    {
        #region Properties

        /// <summary>
        /// Gets or sets the id of the disaster response this user is deployed to.
        /// </summary>
        public int? DisasterReponseId { get; set; }

        /// <summary>
        /// Gets or sets the email address of the user.
        /// </summary>
        public string EmailAddress { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the first name of the user.
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the id of the user.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the last name of the user.
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the role of this user.
        /// </summary>
        public Enums.Role Role { get; set; } = Enums.Role.None;

        /// <summary>
        /// Gets user name portion of the email address of this user.
        /// </summary>
        public string UserName
        {
            get
            {
                return EmailAddress.Substring(0, EmailAddress.IndexOf("@"));
            }
        }

        #endregion
    }
}
