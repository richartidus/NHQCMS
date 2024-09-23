using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.Users
{
    /// <summary>
    /// View model displaying details of a <see cref="User"/>.
    /// </summary>
    public class UserDetailsInfoViewModel : CommonUserViewModelProperties
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserDetailsInfoViewModel"/> class.
        /// </summary>
        /// <param name="user">User to populate the model with.</param>
        public UserDetailsInfoViewModel(User user)
        {
            Id = user.Id;

            Status = user.Status;
            SubStatus = user.SubStatus;
            RankTitleName = user.NatoRankTitle.Name;
            MilitaryServiceName = user.MilitaryService?.Name;
            NatoGradeName = user.NatoGrade?.Name;
            LastName = user.LastName;
            FirstName = user.FirstName;
            NationalityName = user.Nationality.Name;
            if (user.Status == Statuses.National || user.Status == Statuses.Industry)
            {
                DelegationName = user.TryGetDefaultDelegation() != null ? user.TryGetDefaultDelegation().Name : string.Empty;
            }

            OrganisationName = user.Organisation;
            OfficeSymbolName = user.OfficeSymbol?.Name;
            Position = user.Position;
            IsSuperUser = user.SuperUser;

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
            CountryName = user.Country.Name;

            if (user.AssociatedBody != null && user.AssociatedBody is SupportStaff)
            {
                OrganisationName = "NHQC3S";
            }

            if (user.Sessions.Count(s => s.Archived == false) > 0)
            {
                LastLoggedIn = user.Sessions.FirstOrDefault(s => s.Id == user.Sessions
                    .Where(w => w.Archived == false)
                    .Max(m => m.Id))
                    .CreatedDate;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserDetailsInfoViewModel"/> class.
        /// </summary>
        public UserDetailsInfoViewModel()
        {
        }

        /// <summary>
        /// Gets the identifier of the user.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets the rank / title of the user.
        /// </summary>
        [DisplayName("Rank / Title")]
        public string RankTitleName { get; private set; }

        /// <summary>
        /// Gets the Military Service of the user.
        /// </summary>
        [DisplayName("Military Service")]
        public string MilitaryServiceName { get; private set; }

        /// <summary>
        /// Gets the NATO grade of the user.
        /// </summary>
        [DisplayName("NATO Grade")]
        public string NatoGradeName { get; private set; }

        /// <summary>
        /// Gets the nationality of the user.
        /// </summary>
        [DisplayName("Nationality")]
        public string NationalityName { get; private set; }

        /// <summary>
        /// Gets the delegation of the user.
        /// </summary>
        [DisplayName("Delegation")]
        public string DelegationName { get; private set; }

        /// <summary>
        /// Gets the organisation/company of the user.
        /// </summary>
        [DisplayName("Organisation / Company")]
        public string OrganisationName { get; private set; }

        /// <summary>
        /// Gets the office symbol of the user.
        /// </summary>
        [DisplayName("Office Symbol")]
        public string OfficeSymbolName { get; private set; }

        /// <summary>
        /// Gets the country of the user.
        /// </summary>
        [DisplayName("Country")]
        public string CountryName { get; private set; }

        /// <summary>
        /// Gets the users email address.
        /// </summary>
        [DataType(DataType.EmailAddress)]
        public string Email { get; private set; }

        /// <summary>
        /// Gets or sets the list of active accounts that the user has.
        /// </summary>
        public List<Account> Accounts { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user this object represents is the same as the logged in user.
        /// </summary>
        public bool IsCurrentUser { get; set; }

        /// <summary>
        /// Gets or sets a value of the current User that is using the system.
        /// </summary>
        public User CurrentUser { get; set; }

        /// <summary>
        /// Gets a value indicating whether the user is a SuperUser.
        /// </summary>
        public bool IsSuperUser { get; }

        /// <summary>
        /// Gets the last logged in date/time of the user.
        /// </summary>
        [DisplayName("Last Logged In")]
        public DateTimeOffset? LastLoggedIn { get; }
    }
}
