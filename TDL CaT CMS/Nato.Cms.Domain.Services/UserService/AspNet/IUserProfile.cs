namespace Nato.Cms.Domain.Services.UserService.AspNet
{
    /// <summary>
    /// Interface that object representing ASP.NET Profiles must implement.
    /// </summary>
    public interface IUserProfile
    {
        /// <summary>
        /// First name of the user.
        /// </summary>
        string FirstName { get; set; }

        /// <summary>
        /// Last name of the user.
        /// </summary>
        string LastName { get; set; }

        /// <summary>
        /// Name of the company the user works for.
        /// </summary>
        string CompanyName { get; set; }

        /// <summary>
        /// The users job title within their company.
        /// </summary>
        string JobTitle { get; set; }

        /// <summary>
        /// Contact phone number for the user.
        /// </summary>
        string PhoneNumber { get; set; }

        /// <summary>
        /// Commits changes to the users profile.
        /// </summary>
        void Save();
    }
}
