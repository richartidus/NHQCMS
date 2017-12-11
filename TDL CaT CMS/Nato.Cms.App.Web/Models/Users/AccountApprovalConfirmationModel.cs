using System;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// Model for the Account Approval Confirmation.
    /// </summary>
    public class AccountApprovalConfirmationModel
    {
        /// <summary>
        /// The constant name of the NHQC3S organisation.
        /// </summary>
        private const string Nhqc3sName = "NHQC3S";

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountApprovalConfirmationModel"/> class.
        /// </summary>
        /// <param name="account">The <see cref="Account"/> that is being </param>
        /// <param name="selectedRole">The <see cref="Role"/> that has been selected for the <see cref="Account"/>.</param>
        /// <param name="approvalActionType">The type of <see cref="AccountApprovalActionType"/> action.</param>
        public AccountApprovalConfirmationModel(Account account, AccountRole selectedRole, AccountApprovalActionType approvalActionType)
        {
            if (account == null)
            {
                throw new ArgumentNullException(nameof(Account), "Account cannot be null.");
            }

            AccountId = account.Id;
            FirstName = account.User.FirstName;
            LastName = account.User.LastName;
            Nationality = account.User.Nationality.Name;
            WorkingEntity = account.User.Status;
            EmailAddress = account.User.Email;
            ApprovalType = approvalActionType;
            Role = selectedRole;
            SetNatoOrganisationAndSupportStaff(account);
        }

        /// <summary>
        /// Gets or sets the Account Id
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// Gets or sets the selected <see cref="Role"/> for the <see cref="User"/>, if applicable.
        /// </summary>
        public AccountRole? Role { get; set; }

        /// <summary>
        /// Gets or sets the First Name of the <see cref="User"/>.
        /// </summary>
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the Last Name of hte <see cref="User"/>.
        /// </summary>
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the Nationality of the <see cref="User"/>.
        /// </summary>
        [Display(Name = "Nationality")]
        public string Nationality { get; set; }

        /// <summary>
        /// Gets or sets the Working Entity for the <see cref="User"/>.
        /// </summary>
        [Display(Name = "Working Entity")]
        public Statuses WorkingEntity { get; set; }

        /// <summary>
        /// Gets or sets the NATO organisation for the <see cref="User"/>, if applicable.
        /// </summary>
        [Display(Name = "NATO Organisation")]
        public string NatoOrganisation { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="SupportStaff"/> for the <see cref="User"/>, if applicable.
        /// </summary>
        [Display(Name = "Support Staff")]
        public string SupportStaff { get; set; }

        /// <summary>
        /// Gets or sets the email address of the <see cref="User"/>
        /// </summary>
        [Display(Name = "Email Address")]
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the Approval Type for the action.
        /// </summary>
        [Display(Name = "Action")]
        public AccountApprovalActionType ApprovalType { get; set; }

        /// <summary>
        /// Calculate and set the <see cref="NatoOrganisation"/> and <see cref="SupportStaff"/> fields.
        /// </summary>
        /// <param name="account">The <see cref="Account"/> to retrieve details from.</param>
        /// <remarks>
        /// NATO Organisation is only set if the <see cref="User.Status"/> is set to <see cref="Statuses.NATO"/>.
        /// The Organisation name is set to <see cref="Nhqc3sName"/> only if the <see cref="User.AssociatedBody"/>
        /// is a <see cref="SupportStaff"/>.
        /// </remarks>
        private void SetNatoOrganisationAndSupportStaff(Account account)
        {
            if (WorkingEntity == Statuses.NATO)
            {
                NatoOrganisation = account.User.Organisation;

                if (account.User.AssociatedBody != null && account.User.AssociatedBody is SupportStaff)
                {
                    NatoOrganisation = Nhqc3sName;
                    SupportStaff = account.User.AssociatedBody.Name;
                }
            }
        }
    }
}