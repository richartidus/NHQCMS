using Nato.Cms.App.Web.Models.Editors;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Workflows.AccessRequests;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// View model displaying details of a <see cref="User"/>.
    /// </summary>
    public class UserDetailsViewModel : CommonUserViewModelProperties, IUserDetailsViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserDetailsViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC binding.</remarks>
        public UserDetailsViewModel()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserDetailsViewModel"/> class.
        /// </summary>
        /// <param name="user">User to populate the model with.</param>
        /// <param name="currentUser">The current user.</param>
        /// <remarks>Constructor does not populate SelectList properties.</remarks>
        public UserDetailsViewModel(User user, User currentUser)
        {
            Id = user.Id;

            Status = user.Status;
            SubStatus = user.SubStatus;
            RankTitle = user.NatoRankTitle.Name;
            NatoGradeId = user.NatoGrade?.Id;
            NatoGrade = user.NatoGrade?.Name;
            MilitaryServiceId = user.MilitaryService?.Id;
            MilitaryService = user.MilitaryService?.Name;
            LastName = user.LastName;
            FirstName = user.FirstName;
            Nationality = user.Nationality.Name;
            Position = user.Position;
            OrganisationId = currentUser.OrganisationId;
            OfficeSymbolId = user.OfficeSymbol?.Id;
            SuperUser = user.SuperUser;

            Email = user.Email;
            AdditionalEmail = user.AdditionalEmail;
            NsnDsn = user.NsnDsn;
            Phone = user.Phone;
            Fax = user.Fax;

            AddressLine1 = user.AddressLine1;
            AddressLine2 = user.AddressLine2;
            AddressLine3 = user.AddressLine3;
            City = user.City;
            State = user.State;
            ZipCode = user.ZipCode;
            CountryId = user.Country.Id;

            IsCurrentUser = currentUser.Id == user.Id;
            IsCurrentUserSuperUser = currentUser.SuperUser;

            if (user.Status != Statuses.NATO)
            {
                Organisation = user.Organisation;
            }
            else
            {
                NatoOrganisationName = user.Organisation;

                if (user.IsNatoSupportStaff())
                {
                    NatoOrganisationName = "NHQC3S";
                    SupportStaffName = user.AssociatedBody.Name;
                }
            }

            if (user.NatoRankTitle.RankOrTitle == Domain.Models.Enums.RankTitle.Rank)
            {
                RankId = user.NatoRankTitle.Id;
            }
            else
            {
                TitleId = user.NatoRankTitle.Id;
            }
        }

        /// <summary>
        /// Gets or sets the ID of the user within the CMS database.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets the rank / title of the user.
        /// </summary>
        /// /// <remarks>
        /// This field cannot be updated and is used for views only.
        /// </remarks>
        [DisplayName("Rank / Title")]
        public string RankTitle { get; private set; }

        /// <summary>
        /// Gets the NATO grade of the user.
        /// </summary>
        /// /// <remarks>
        /// This field cannot be updated and is used for views only.
        /// </remarks>
        [DisplayName("NATO Grade")]
        public string NatoGrade { get; private set; }

        /// <summary>
        /// Gets the Military Service of the user.
        /// </summary>
        /// /// <remarks>
        /// This field cannot be updated and is used for views only.
        /// </remarks>
        [DisplayName("Military Service")]
        public string MilitaryService { get; private set; }

        /// <summary>
        /// Gets or sets a list of Nationalities
        /// </summary>
        public SelectList Nationalities { get; set; }

        /// <summary>
        /// Gets or sets the list of nations for nationality drop-down.
        /// </summary>
        /// <remarks>
        /// Not a SelectList because data attributes are used client-side.
        /// </remarks>
        [DisplayName("Nationality")]
        public int? NationalityId { get; set; }


        ///// <summary>
        ///// Gets or sets a list of Nationalities
        ///// </summary>
        //public SelectList Nationalities { get; set; }

        /// <summary>
        /// Gets or sets the list of nations for nationality drop-down.
        /// </summary>
        /// <remarks>
        /// Not a SelectList because data attributes are used client-side.
        /// </remarks>
        //[DisplayName("Nationality")]
        //public int? NationalityId { get; set; }


        /// <summary>
        /// Gets the nationality of the user.
        /// </summary>
        /// <remarks>
        /// This field cannot be updated and is used for views only.
        /// </remarks>
        public string Nationality { get; private set; }

        /// <summary>
        /// Gets the users email address.
        /// </summary>
        /// <remarks>
        /// This field cannot be updated and is used for views only.
        /// </remarks>
        [DataType(DataType.EmailAddress)]
        public string Email { get; private set; }

        /// <summary>
        /// Gets or sets the list of active accounts that the user has.
        /// </summary>
        public List<Account> Accounts { get; set; }

        /// <summary>
        /// Gets or sets the chosen office symbol.
        /// </summary>
        [DisplayName("Office Symbol")]
        public int? OfficeSymbolId { get; set; }

        /// <summary>
        /// Gets or Sets the list of NATO Organisations
        /// </summary>
        public SelectList Organisations { get; set; }

        /// <summary>
        /// Gets or sets the chosen organisation.
        /// </summary>
        [DisplayName("NATO Organisation")]
        public int? OrganisationId { get; set; }

        /// <summary>
        /// Gets or sets the name of the NATO organisation.
        /// </summary>
        public string NatoOrganisationName { get; set; }

        /// <summary>
        /// Gets or sets the name of the Support Staff.
        /// </summary>
        [DisplayName("Support Staff")]
        public string SupportStaffName { get; set; }

        /// <summary>
        /// Gets or sets the office symbols available to the user.
        /// </summary>
        public SelectList OfficeSymbols { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user that is being edited has Super User privileges.
        /// </summary>
        [Display(Name = "Super User")]
        public bool SuperUser { get; set; }

        /// <summary>
        /// Gets a value indicating whether the current logged in user is the same as the user that is being edited.
        /// </summary>
        public bool IsCurrentUser { get; }

        /// <summary>
        /// Gets a value indicating whether the current logged in user has Super User privileges.
        /// </summary>
        public bool IsCurrentUserSuperUser { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the user being updated is eligible for Super user status.
        /// </summary>
        public bool EligibleForSuperUser { get; set; }

        /// <summary>
        /// Return an update request, containing existing details for the user.
        /// </summary>
        /// <param name="user">User to retrieve existing details from.</param>
        /// <returns>An update request, containing existing details for the user.</returns>
        public IUserDetailsViewModel ToUpdateRequest(User user)
        {
            OrganisationId = user.OrganisationId;
            Email = user.Email;
            Nationality = user.Nationality.Name;

            return this;
        }
    }
}
