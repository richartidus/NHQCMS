using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// View model displaying details of a <see cref="User"/>.
    /// </summary>
    public class UserDetailsViewModel : CommonUserViewModelProperties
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
        /// <remarks>Constructor does not populate SelectList properties.</remarks>
        public UserDetailsViewModel(User user)
        {
            AddressLine1 = user.AddressLine1;
            AdditionalEmail = user.AdditionalEmail;
            City = user.City;
            CountryId = user.Country.Id;
            Email = user.Email;
            Fax = user.Fax;
            FirstName = user.FirstName;
            AddressLine2 = user.AddressLine2;
            Id = user.Id;
            LastName = user.LastName;
            MilitaryServiceId = user.MilitaryService?.Id;
            NsnDsn = user.NsnDsn;
            Phone = user.Phone;
            Position = user.Position;
            RankId = user.NatoRankTitle.Id;
            State = user.State;
            Status = user.Status;
            AddressLine3 = user.AddressLine3;
            SubStatus = user.SubStatus;
            TitleId = user.NatoRankTitle.Id;
            ZipCode = user.ZipCode;
            RankTitle = user.NatoRankTitle.Name;
            Nationality = user.Nationality.Name;

            if (user.Status != User.Statuses.NATO)
            {
                Organisation = user.Organisation;
            }

            if (user.NatoRankTitle.RankOrTitle == NatoRankTitle.RankTitle.Rank)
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
        /// Gets or sets the ID of the NATO organisation the user belongs to.
        /// </summary>
        [DisplayName("NATO Organisation")]
        public int? OrganisationId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the associated body the user is associated with.
        /// </summary>
        [DisplayName("Associated Body")]
        public int? AssociatedBodyId { get; set; }

        /// <summary>
        /// Gets or sets the list of NATO ranks for the rank drop-down.
        /// </summary>
        public SelectList Ranks { get; set; }

        /// <summary>
        /// Gets or sets the list of titles for the title drop-down.
        /// </summary>
        public SelectList Titles { get; set; }

        /// <summary>
        /// Gets or sets the list of organisations for the organisation drop-down.
        /// </summary>
        public SelectList Organisations { get; set; }

        /// <summary>
        /// Gets or sets the list of support staff for the support staff drop-down.
        /// </summary>
        public SelectList SupportStaffs { get; set; }

        /// <summary>
        /// Gets or sets the list of active accounts that the user has.
        /// </summary>
        public List<Account> Accounts { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user this object represents is the same as the logged in user.
        /// </summary>
        public bool IsCurrentUser { get; set; }

        /// <summary>
        /// Gets or sets the military service the user is identified by.
        /// </summary>
        public MilitaryService MilitaryService { get; set; }

        /// <summary>
        /// Gets or sets the selected military service that the user is identified by.
        /// </summary>
        [Display(Name = "Military Service")]
        public int? MilitaryServiceId { get; set; }

        /// <summary>
        /// Gets or sets the list of <see cref="MilitaryService"/> entities that the user can choose from.
        /// </summary>
        public SelectList MilitaryServices { get; set; }
    }
}
