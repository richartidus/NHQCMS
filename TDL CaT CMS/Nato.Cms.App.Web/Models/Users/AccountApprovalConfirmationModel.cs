using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// Model for the Account Approval Confirmation.
    /// </summary>
    public class AccountApprovalConfirmationModel
    {
        /// <summary>
        /// Gets or sets the Account Id
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// Gets or sets the selected <see cref="AccountRole"/> for the <see cref="User"/>, if applicable.
        /// </summary>
        public AccountRole? AccountRole { get; set; }

        /// <summary>
        /// Gets or sets the First Name of the <see cref="User"/>.
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the Last Name of hte <see cref="User"/>.
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the Nationality of the <see cref="User"/>.
        /// </summary>
        public string Nationality { get; set; }

        /// <summary>
        /// Gets or sets the Working Eni
        /// </summary>
        public string WorkingEntity { get; set; }

        /// <summary>
        /// Gets or sets the NATO organisation for the <see cref="User"/>, if applicable.
        /// </summary>
        public string NatoOrganisation { get; set; }

        /// <summary>
        /// Gets or sets the email address of the <see cref="User"/>
        /// </summary>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the Approval Type for the action.
        /// </summary>
        public AccountApprovalActionType ApprovalType { get; set; }

    }
}