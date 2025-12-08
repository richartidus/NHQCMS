using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Accounts;
using Nato.Cms.App.Web.Models.Users.Enums;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// Model for the Update User Confirmation Modal.
    /// </summary>
    public class UpdateUserConfirmationViewModel
    {
        /// <summary>
        /// The constant name of the NHQC3S organisation.
        /// </summary>
        private const string Nhqc3sName = "NHQC3S";

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUserConfirmationViewModel"/> class.
        /// </summary>
        /// <param name="account">The <see cref="Account"/> that is being </param>
        /// <param name="selectedRole">The <see cref="Role"/> that has been selected for the <see cref="Account"/>.</param>
        /// <param name="approvalActionType">The type of <see cref="AccountApprovalActionType"/> action.</param>
        /// <exception cref="ArgumentNullException">Thrown if the <see cref="Account"/> is null.</exception>
        //public UpdateUserConfirmationViewModel(Account account, AccountRole selectedRole, AccountApprovalActionType approvalActionType)
        public UpdateUserConfirmationViewModel()
        {
            /*
            if (account == null)
            {
                throw new ArgumentNullException(nameof(account), "Account cannot be null.");
            }
            */

            //AccountId = account.Id;
            //FirstName = account.User.FirstName;
            //LastName = account.User.LastName;
            //Nationality = account.User.Nationality.Name;
            //Delegation = account.User.DefaultDelegation.Name;
            //WorkingEntity = account.User.Status;
            //EmailAddress = account.User.Email;
            //Action = approvalActionType;
            //ActualRole = account.Approved ? account.Role : selectedRole;
            //SetNatoOrganisationAndSupportStaff(account);
        }

        /// <summary>
        /// Gets or sets the First Name of the <see cref="User"/>.
        /// </summary>
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the Last Name of the <see cref="User"/>.
        /// </summary>
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the Nationality of the <see cref="User"/>.
        /// </summary>
        [Display(Name = "Nationality")]
        public string Nationality { get; set; }

        /// <summary>
        /// Gets or sets the Delegation of the <see cref="User"/>.
        /// </summary>
        [Display(Name = "Delegation")]
        public string Delegation { get; set; }

        /// <summary>
        /// Gets or sets the existing Delegation of the <see cref="User"/> in the event that the Delegation is changed.
        /// </summary>
        public string ExistingDelegation { get; set; }

        /// <summary>
        /// Gets or sets the Working Entity for the <see cref="User"/>.
        /// </summary>
        [Display(Name = "Working Entity")]
        public string WorkingEntity { get; set; }

        // public Statuses? Status { get; set; }

        /// <summary>
        /// Gets or sets the Sub-Status for the <see cref="User"/>.
        /// </summary>
        [Display(Name = "Mil / Civ")]
        public string SubStatus { get; set; }

        // public SubStatuses? SubStatus { get; set; }

        /// <summary>
        /// Gets or sets the Rank for the <see cref="User"/>.
        /// </summary>
        [Display(Name = "Rank")]
        public string Rank { get; set; }

        /// <summary>
        /// Gets or sets the Title for the <see cref="User"/>.
        /// </summary>
        [Display(Name = "Title")]
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the Military Service for the <see cref="User"/>.
        /// </summary>
        [Display(Name = "Military Service")]
        public string MilitaryService { get; set; }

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
        /// Gets or sets the company or organisation for the <see cref="User"/>, if applicable.
        /// </summary>
        [Display(Name = "Org. / Company")]
        public string Organisation { get; set; }

        /// <summary>
        /// Gets or sets the position or job title for the <see cref="User"/>, if applicable.
        /// </summary>
        [Display(Name = "Position / Job Title")]
        public string Position { get; set; }

        /// <summary>
        /// Gets or sets the email address of the <see cref="User"/>
        /// </summary>
        [Display(Name = "Email Address")]
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the additional email address of the <see cref="User"/>
        /// </summary>
        [Display(Name = "Additional Email Addr")]
        public string AdditionalEmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the NATO / National Communications Network of the <see cref="User"/>
        /// </summary>
        [Display(Name = "NATO / Nat Comms Network")]
        public string NsnDsn { get; set; }

        /// <summary>
        /// Gets or sets the phone number of the <see cref="User"/>
        /// </summary>
        [Display(Name = "Phone")]
        public string Phone { get; set; }

        /// <summary>
        /// Gets or sets the fax number of the <see cref="User"/>
        /// </summary>
        [Display(Name = "Fax")]
        public string Fax { get; set; }

        /// <summary>
        /// Gets or sets the first line of the address of the <see cref="User"/>
        /// </summary>
        [Display(Name = "Address 1")]
        public string AddressLine1 { get; set; }

        /// <summary>
        /// Gets or sets the second line of the address of the <see cref="User"/>
        /// </summary>
        [Display(Name = "Address 2")]
        public string AddressLine2 { get; set; }

        /// <summary>
        /// Gets or sets the third line of the address of the <see cref="User"/>
        /// </summary>
        [Display(Name = "Address 3")]
        public string AddressLine3 { get; set; }

        /// <summary>
        /// Gets or sets the city of the <see cref="User"/>
        /// </summary>
        [Display(Name = "City")]
        public string City { get; set; }

        /// <summary>
        /// Gets or sets the state of the <see cref="User"/>
        /// </summary>
        [Display(Name = "State")]
        public string State { get; set; }

        /// <summary>
        /// Gets or sets the zip code of the <see cref="User"/>
        /// </summary>
        [Display(Name = "Zip Code")]
        public string ZipCode { get; set; }

        /// <summary>
        /// Gets or sets the country of the <see cref="User"/>
        /// </summary>
        [Display(Name = "Country")]
        public string Country { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether a delegation changed warning should be displayed
        /// </summary>
        public bool ShowDelegationChangeWarning { get; set; }

        /// <summary>
        /// Gets or sets the number of group accounts held by this <see cref="User"/>
        /// </summary>
        public int GroupAccounts { get; set; }

        /// <summary>
        /// Gets or sets the candidate Heads of Delegation for the group accounts held by this <see cref="User"/>
        /// </summary>
        public List<NominateHodViewModel> CandidateHods { get; set; }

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
            /*
            if (WorkingEntity == Statuses.NATO)
            {
                NatoOrganisation = account.User.Organisation;

                if (account.User.AssociatedBody != null && account.User.AssociatedBody is SupportStaff)
                {
                    NatoOrganisation = Nhqc3sName;
                    SupportStaff = account.User.AssociatedBody.Name;
                }
            }
            */
        }
    }
}