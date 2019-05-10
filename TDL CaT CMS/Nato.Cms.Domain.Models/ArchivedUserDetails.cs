using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Entity to store the details of archived <see cref="User"/>s.
    /// </summary>
    public class ArchivedUserDetails : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ArchivedUserDetails"/> class.
        /// </summary>
        public ArchivedUserDetails()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ArchivedUserDetails"/> class.
        /// </summary>
        /// <param name="id">The Id of the entity.</param>
        public ArchivedUserDetails(int id)
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ArchivedUserDetails"/> class.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being archived.</param>
        public ArchivedUserDetails(User user)
        {
            user.EnsureNotNull(nameof(user));

            FirstName = user.FirstName;
            LastName = user.LastName;
            Email = user.Email;
            AdditionalEmail = user.AdditionalEmail;
            AddressLine1 = user.AddressLine1;
            AddressLine2 = user.AddressLine2;
            AddressLine3 = user.AddressLine3;
            Status = user.Status;
            SubStatus = user.SubStatus;
            Organisation = user.Organisation;
            Position = user.Position;
            Phone = user.Phone;
            Fax = user.Fax;
            NsnDsn = user.NsnDsn;
            City = user.City;
            State = user.State;
            ZipCode = user.ZipCode;
            SuperUser = user.SuperUser;
            NatoRankTitle = user.NatoRankTitle;
            NatoGrade = user.NatoGrade;
            NatoAgency = user.NatoAgency;
            Country = user.Country;
            Nationality = user.Nationality;
            AssociatedBody = user.AssociatedBody;
            OfficeSymbol = user.OfficeSymbol;
            MilitaryService = user.MilitaryService;
            MultinationalOrganisation = user.MultinationalOrganisation;
            ArchivedUserEntity = user;
        }

        /// <summary>
        /// Gets or sets the last name of the archived <see cref="User"/>.
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the first name of the archived <see cref="User"/>.
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the status of the archived <see cref="User"/>.
        /// </summary>
        public Statuses Status { get; set; }

        /// <summary>
        /// Gets or sets the sub status of the archived <see cref="User"/>.
        /// </summary>
        public SubStatuses? SubStatus { get; set; }

        /// <summary>
        /// Gets or sets the name of the organisation that the archived <see cref="User"/> is part of.
        /// </summary>
        public string Organisation { get; set; }

        /// <summary>
        /// Gets or sets the position of the archived <see cref="User"/> in their company.
        /// </summary>
        public string Position { get; set; }

        /// <summary>
        /// Gets or sets the email address of the archived <see cref="User"/>.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the additional email address of the archived <see cref="User"/>.
        /// </summary>
        public string AdditionalEmail { get; set; }

        /// <summary>
        /// Gets or sets the phone number of the archived <see cref="User"/>.
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Gets or sets the NSN/DSN number of the archived <see cref="User"/>.
        /// </summary>
        public string NsnDsn { get; set; }

        /// <summary>
        /// Gets or sets the fax number of the archived <see cref="User"/>.
        /// </summary>
        public string Fax { get; set; }

        /// <summary>
        /// Gets or sets the 1st line of the archived <see cref="User"/>'s address.
        /// </summary>
        public string AddressLine1 { get; set; }

        /// <summary>
        /// Gets or sets the 2nd line of the archived <see cref="User"/>'s address.
        /// </summary>
        public string AddressLine2 { get; set; }

        /// <summary>
        /// Gets or sets the 3rd line of the archived <see cref="User"/>'s address.
        /// </summary>
        public string AddressLine3 { get; set; }

        /// <summary>
        /// Gets or sets the city of residence of the archived <see cref="User"/>.
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// Gets or sets the archived <see cref="User"/>'s state of residence.
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// Gets or sets the zip code of the archived <see cref="User"/>'s address.
        /// </summary>
        public string ZipCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the archived <see cref="User"/> was a super user.
        /// </summary>
        public bool SuperUser { get; set; }

        /// <summary>
        /// Gets or sets the NATO rank (or title) of the archived <see cref="User"/>.
        /// </summary>
        public virtual NatoRankTitle NatoRankTitle { get; set; }

        /// <summary>
        /// Gets or sets the NATO grade of the archived <see cref="User"/>.
        /// </summary>
        public virtual NatoRankTitle NatoGrade { get; set; }

        /// <summary>
        /// Gets or sets the nationality of the archived <see cref="User"/>.
        /// </summary>
        public virtual Nation Nationality { get; set; }

        /// <summary>
        /// Gets or sets the archived <see cref="User"/>'s country of residence.
        /// </summary>
        public virtual Nation Country { get; set; }

        /// <summary>
        /// Gets or sets the associated body of the archived <see cref="User"/>.
        /// </summary>
        public virtual DocumentOwner AssociatedBody { get; set; }

        /// <summary>
        /// Gets or sets the NATO agency the archived <see cref="User"/> is part of (if any).
        /// </summary>
        public virtual NatoAgency NatoAgency { get; set; }

        /// <summary>
        /// Gets or sets the office symbol for the archived <see cref="User"/> when working with an <see cref="ImsDocument"/>.
        /// </summary>
        public virtual OfficeSymbol OfficeSymbol { get; set; }

        /// <summary>
        /// Gets or sets the military service of the archived <see cref="User"/>.
        /// </summary>
        public virtual MilitaryService MilitaryService { get; set; }

        /// <summary>
        /// Gets or sets the archived <see cref="User"/>'s multinational organisation.
        /// </summary>
        public virtual MultinationalOrganisation MultinationalOrganisation { get; set; }

        /// <summary>
        /// Gets the <see cref="User"/> entity that is archived.
        /// </summary>
        public virtual User ArchivedUserEntity { get; private set; }
    }
}
