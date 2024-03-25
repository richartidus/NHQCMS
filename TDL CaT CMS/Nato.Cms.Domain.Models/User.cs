using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Services.UserService.Exceptions;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a user in the system
    /// </summary>
    public class User : DataStoreEntityBase
    {
        /// <summary>
        /// Maximum length for fields that store names.
        /// </summary>
        public const int NameMaxLength = 50;

        /// <summary>
        /// Maximum length for fields that store phone numbers.
        /// </summary>
        public const int PhoneMaxLength = 20;

        /// <summary>
        /// Maximum length for fields that store address information.
        /// </summary>
        public const int AddressMaxLength = 200;

        /// <summary>
        /// Regular expression for email validation.
        /// </summary>
        /// <remarks>
        /// Using format from: http://stackoverflow.com/questions/16167983/best-regular-expression-for-email-validation-in-c-sharp
        /// </remarks>
        private const string ValidEmailCharactersRegularExpression =
            @"[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?\.)+[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?";

        /// <summary>
        /// Regular expression for removing whitespace.
        /// </summary>
        private const string RemoveWhitespaceRegularExpression = @"\s+";

        /// <summary>
        /// Member variable for the <see cref="NatoGrade"/> property.
        /// </summary>
        private NatoRankTitle _natoGrade;

        /// <summary>
        /// Member variable for <see cref="AdditionalEmail"/> property
        /// </summary>
        private string _additionalEmail;

        /// <summary>
        /// Member variable for <see cref="AddressLine1"/> property
        /// </summary>
        private string _addressLine1;

        /// <summary>
        /// Member variable for <see cref="AddressLine2"/> property
        /// </summary>
        private string _addressLine2;

        /// <summary>
        /// Member variable for <see cref="AddressLine3"/> property
        /// </summary>
        private string _addressLine3;

        /// <summary>
        /// Member variable for <see cref="City"/> property
        /// </summary>
        private string _city = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Email"/> property
        /// </summary>
        private string _email = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Fax"/> property
        /// </summary>
        private string _fax;

        /// <summary>
        /// Member variable for <see cref="FirstName"/> property
        /// </summary>
        private string _firstName = string.Empty;

        /// <summary>
        /// Member variable for <see cref="LastName"/> property
        /// </summary>
        private string _lastName = string.Empty;

        /// <summary>
        /// Member variable for <see cref="NsnDsn"/> property
        /// </summary>
        private string _nsnDsn;

        /// <summary>
        /// Member variable for <see cref="Organisation"/> property
        /// </summary>
        private string _organisation = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Phone"/> property
        /// </summary>
        private string _phone = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Position"/> property
        /// </summary>
        private string _position = string.Empty;

        /// <summary>
        /// Member variable for <see cref="State"/> property
        /// </summary>
        private string _state;

        /// <summary>
        /// Member variable for <see cref="ZipCode"/> property
        /// </summary>
        private string _zipCode = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="User"/> class.
        /// </summary>
        /// <remarks>Constructor for Mock.</remarks>
        public User()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="User"/> class.
        /// </summary>
        /// <param name="id">Database ID for the user.</param>
        public User(int id)
            : base(id)
        {
        }

        /// <summary>
        /// Gets or sets the ID of the users account in ASP .NET Membership (which is used by Extranet Collaboration Manager).
        /// </summary>
        public Guid? AspNetMembershipId { get; set; }

        /// <summary>
        /// Gets the Id of the organisation that the user is associated with.
        /// </summary>
        /// <remarks>This is exclusively used for Request Access operations.</remarks>
        public int? OrganisationId
        {
            get
            {
                int? natoOrganisationId = null;

                if (NatoAgency != null)
                {
                    natoOrganisationId = NatoAgency.Id;
                }
                else if (AssociatedBody != null && AssociatedBody is SupportStaff)
                {
                    natoOrganisationId = (int)NatoOrganisations.NHQC3S;
                }
                else if (AssociatedBody != null)
                {
                    natoOrganisationId = AssociatedBody.Id;
                }

                return natoOrganisationId;
            }
        }

        /// <summary>
        /// Gets or sets the last name of the user.
        /// </summary>
        [DisplayName("Last Name")]
        public string LastName
        {
            get
            {
                return _lastName;
            }

            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("Last Name cannot be empty.");
                }

                if (value.Length > NameMaxLength)
                {
                    throw new ArgumentException("Last name cannot exceed " + NameMaxLength + " characters.");
                }

                _lastName = value;
            }
        }

        /// <summary>
        /// Gets or sets the first name of the user.
        /// </summary>
        [DisplayName("First Name")]
        public string FirstName
        {
            get
            {
                return _firstName;
            }

            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("First Name cannot be empty.");
                }

                if (value.Length > NameMaxLength)
                {
                    throw new ArgumentException("First name cannot exceed " + NameMaxLength + " characters.");
                }

                _firstName = value;
            }
        }

        /// <summary>
        /// Gets the users full name.
        /// </summary>
        public string FullName => $"{FirstName} {LastName}";

        /// <summary>
        /// Gets the users display name.
        /// </summary>
        public string DisplayName => $"{NatoRankTitle.Name} {FirstName} {LastName}, {(Delegation != null ? Delegation.Abbreviation : Nationality.Abbreviation)}";

        /// <summary>
        /// Gets or sets the status the user belongs to.
        /// </summary>
        public Statuses Status { get; set; }

        /// <summary>
        /// Gets or sets the sub status the user has within their main status (e.g. Military or Civilian).
        /// </summary>
        public SubStatuses? SubStatus { get; set; }

        /// <summary>
        /// Gets or sets the organisation the user belongs to.
        /// </summary>
        public string Organisation
        {
            get
            {
                return _organisation;
            }

            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("Organisation cannot be empty.");
                }

                if (value.Length > NameMaxLength)
                {
                    throw new ArgumentException("Organisation cannot exceed " + NameMaxLength + " characters.");
                }

                _organisation = value;
            }
        }

        /// <summary>
        /// Gets or sets the users position within their company.
        /// </summary>
        public string Position
        {
            get
            {
                return _position;
            }

            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("Position cannot be empty.");
                }

                if (value.Length > NameMaxLength)
                {
                    throw new ArgumentException("Position cannot exceed " + NameMaxLength + " characters.");
                }

                _position = value;
            }
        }

        /// <summary>
        /// Gets or sets the email address of the user.
        /// </summary>
        [DataType(DataType.EmailAddress)]
        public string Email
        {
            get
            {
                return _email;
            }

            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("Email cannot be empty.");
                }

                var regex = new Regex(ValidEmailCharactersRegularExpression);
                if (!regex.IsMatch(value))
                {
                    throw new ArgumentException("Email contains invalid characters.");
                }

                _email = value;
            }
        }

        /// <summary>
        /// Gets or sets the additional email address of the user.
        /// </summary>
        public string AdditionalEmail
        {
            get
            {
                return _additionalEmail;
            }

            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    value = value.Trim();
                    var regex = new Regex(ValidEmailCharactersRegularExpression);
                    if (!regex.IsMatch(value))
                    {
                        throw new ArgumentException("Additional Email contains invalid characters.");
                    }
                }
                else
                {
                    value = null;
                }

                _additionalEmail = value;
            }
        }

        /// <summary>
        /// Gets or sets the users phone number in international format.
        /// </summary>
        public string Phone
        {
            get
            {
                return _phone;
            }

            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("Phone cannot be empty.");
                }

                if (value.Length > PhoneMaxLength)
                {
                    throw new ArgumentException("Phone cannot exceed " + PhoneMaxLength + " characters.");
                }

                value = value.Replace(" ", string.Empty).Replace("+", string.Empty);

                var regex = new Regex(CommonRegex.NUMERIC_SPACE_REGULAR_EXPRESSION);
                if (!regex.IsMatch(value))
                {
                    throw new ArgumentException("Phone contains invalid characters.");
                }

                _phone = value;
            }
        }

        /// <summary>
        /// Gets the <see cref="Phone"/> property formatted with the + symbol at the start.
        /// </summary>
        public string FormattedPhone => $"+{Phone}";

        /// <summary>
        /// Gets or sets the users NSN/DSN number.
        /// </summary>
        public string NsnDsn
        {
            get
            {
                return _nsnDsn;
            }

            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    var whitespaceRegex = new Regex(RemoveWhitespaceRegularExpression);
                    whitespaceRegex.Replace(value, string.Empty);

                    if (value.Length > PhoneMaxLength)
                    {
                        throw new ArgumentException(
                            "NATO Communications Network cannot exceed " + PhoneMaxLength + " characters.");
                    }

                    var regex = new Regex(CommonRegex.ALPHA_NUMERIC_HYPHEN_SPACE_REGULAR_EXPRESSION);
                    if (!regex.IsMatch(value))
                    {
                        throw new ArgumentException("NATO Communications Network contains invalid characters.");
                    }
                }
                else
                {
                    value = null;
                }

                _nsnDsn = value;
            }
        }

        /// <summary>
        /// Gets or sets the users fax number, in international format.
        /// </summary>
        public string Fax
        {
            get
            {
                return _fax;
            }

            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    value = value.Trim();

                    value = value.Replace(" ", string.Empty).Replace("+", string.Empty);

                    if (value.Length > PhoneMaxLength)
                    {
                        throw new ArgumentException("Fax cannot exceed " + PhoneMaxLength + " characters.");
                    }

                    var regex = new Regex(CommonRegex.NUMERIC_SPACE_REGULAR_EXPRESSION);
                    if (!regex.IsMatch(value))
                    {
                        throw new ArgumentException("Fax contains invalid characters.");
                    }
                }
                else
                {
                    value = null;
                }

                _fax = value;
            }
        }

        /// <summary>
        /// Gets or sets the 1st line of the users address.
        /// </summary>
        public string AddressLine1
        {
            get
            {
                return _addressLine1;
            }

            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    value = value.Trim();

                    if (value.Length > AddressMaxLength)
                    {
                        throw new ArgumentException(
                            "Address Line 1 cannot exceed " + AddressMaxLength + " characters.");
                    }
                }
                else
                {
                    value = null;
                }

                _addressLine1 = value;
            }
        }

        /// <summary>
        /// Gets or sets the 2nd line of the users address.
        /// </summary>
        public string AddressLine2
        {
            get
            {
                return _addressLine2;
            }

            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    value = value.Trim();

                    if (value.Length > AddressMaxLength)
                    {
                        throw new ArgumentException(
                            "Address Line 2 cannot exceed " + AddressMaxLength + " characters.");
                    }
                }
                else
                {
                    value = null;
                }

                _addressLine2 = value;
            }
        }

        /// <summary>
        /// Gets or sets the 3rd line of the users address.
        /// </summary>
        public string AddressLine3
        {
            get
            {
                return _addressLine3;
            }

            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    value = value.Trim();

                    if (value.Length > AddressMaxLength)
                    {
                        throw new ArgumentException(
                            "Address Line 3 cannot exceed " + AddressMaxLength + " characters.");
                    }
                }
                else
                {
                    value = null;
                }

                _addressLine3 = value;
            }
        }

        /// <summary>
        /// Gets or sets the city the user lives in.
        /// </summary>
        public string City
        {
            get
            {
                return _city;
            }

            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("City cannot be empty.");
                }

                if (value.Length > AddressMaxLength)
                {
                    throw new ArgumentException("City cannot exceed " + AddressMaxLength + " characters.");
                }

                _city = value;
            }
        }

        /// <summary>
        /// Gets or sets the state of the users address.
        /// </summary>
        public string State
        {
            get
            {
                return _state;
            }

            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    value = value.Trim();

                    if (value.Length > AddressMaxLength)
                    {
                        throw new ArgumentException("State cannot exceed " + AddressMaxLength + " characters.");
                    }
                }
                else
                {
                    value = null;
                }

                _state = value;
            }
        }

        /// <summary>
        /// Gets or sets the zip code of the users address.
        /// </summary>
        public string ZipCode
        {
            get
            {
                return _zipCode;
            }

            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("ZIP Code cannot be empty.");
                }

                if (value.Length > AddressMaxLength)
                {
                    throw new ArgumentException("ZIP Code cannot exceed " + AddressMaxLength + " characters.");
                }

                _zipCode = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether the user has Super User privileges or not.
        /// </summary>
        public bool SuperUser { get; set; } = false;

        /// <summary>
        /// Gets or sets the token used when creating a user account.
        /// </summary>
        public string CreationToken { get; set; }

        /// <summary>
        /// Gets or sets the NATO rank (or title) the user has.
        /// </summary>
        public virtual NatoRankTitle NatoRankTitle { get; set; }

        /// <summary>
        /// Gets or sets the NATO Grade for the user.
        /// </summary>
        public virtual NatoRankTitle NatoGrade
        {
            get
            {
                return _natoGrade;
            }

            set
            {
                if (value != null && value.RankOrTitle != RankTitle.NatoGrade)
                {
                    throw new ArgumentException($"{nameof(NatoGrade.RankOrTitle)} must be a NATO grade.", nameof(NatoGrade));
                }

                _natoGrade = value;
            }
        }

        /// <summary>
        /// Gets or sets the users nationality.
        /// </summary>
        public virtual Nation Nationality { get; set; }

        /// <summary>
        /// Gets or sets the users country for their address.
        /// </summary>
        public virtual Nation Country { get; set; }

        /// <summary>
        /// Gets or sets the users Delegation.
        /// </summary>
        public virtual Nation Delegation { get; set; }

        /// <summary>
        /// Gets or sets the participating entity the user is associated with.
        /// </summary>
        public virtual DocumentOwner AssociatedBody { get; set; }

        /// <summary>
        /// Gets or sets the NATO agency the user is a part of (if any).
        /// </summary>
        public virtual NatoAgency NatoAgency { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="OfficeSymbol"/> for the user when working with an <see cref="ImsDocument"/>.
        /// </summary>
        public virtual OfficeSymbol OfficeSymbol { get; set; }

        /// <summary>
        /// Gets or sets the accounts that belong to the user.
        /// </summary>
        public virtual ICollection<Account> Accounts { get; set; }

        /// <summary>
        /// Gets or sets the accounts that belong to the user.
        /// </summary>
        public virtual ICollection<Account> ApprovingAccounts { get; set; }

        /// <summary>
        /// Gets or sets the accounts that belong to the user.
        /// </summary>
        public virtual ICollection<Account> ActivatingAccounts { get; set; }

        /// <summary>
        /// Gets or sets the MilitaryService.
        /// </summary>
        public virtual MilitaryService MilitaryService { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="MultinationalOrganisation"/>.
        /// </summary>
        public virtual MultinationalOrganisation MultinationalOrganisation { get; set; }

        /// <summary>
        /// Gets or sets <see cref="Notification"/> that belong to this <see cref="User"/>.
        /// </summary>
        public virtual ICollection<Notification> Notifications { get; set; }


        /// <summary>
        /// Gets or sets the most recent <see cref="UserSession"/>s that belong to this <see cref="User"/>.
        /// </summary>
        public virtual ICollection<UserSession> Sessions { get; set; }

        /// <summary>
        /// Set the email to a non-routable address.
        /// </summary>
        public void SetArchivedEmail()
        {
            _email = $"user{Id}@domain.invalid";
        }

        /// <summary>
        /// Returns the <see cref="DocumentOwner"/> for the <see cref="User"/>.
        /// </summary>
        /// <returns>The <see cref="DocumentOwner"/> for the <see cref="User"/>.</returns>
        public DocumentOwner GetUserOwner()
        {
            var participatingEntity = default(DocumentOwner);

            if (AssociatedBody == null)
            {
                if (MultinationalOrganisation == null)
                {
                    // Default to Nationality. Safety net to stop this method from breaking the application where users have not set their Delegation
                    participatingEntity = Delegation != null ? Delegation : Nationality;
                }
                else
                {
                    participatingEntity = MultinationalOrganisation;
                }
            }
            else
            {
                participatingEntity = AssociatedBody;
            }

            return participatingEntity;
        }

        /// <summary>
        /// Retrieve the <see cref="DocumentOwner"/> for the provided <see cref="Group"/>.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to retrieve the <see cref="DocumentOwner"/> for.</param>
        /// <returns>The <see cref="DocumentOwner"/> for the provided <see cref="Group"/>.</returns>
        public DocumentOwner GetDocumentOwner(Group group)
        {
            var documentOwner = default(DocumentOwner);
            try
            {
                var account = group.GetAccount(this);

                if (account.AdditionalAccountRole != null)
                {
                    documentOwner = account.AdditionalAccountRole;
                }
                else
                {
                    documentOwner = GetUserOwner();
                }
            }
            catch (GroupAccountNotFoundException)
            {
                documentOwner = GetUserOwner();
            }

            return documentOwner;
        }

        /// <summary>
        /// To strings the user.
        /// </summary>
        /// <returns>The name of the user and their nationality.</returns>
        public override string ToString()
        {
            return $"{NatoRankTitle.Name} {FirstName} {LastName}, {(Delegation != null ? Delegation.Abbreviation : Nationality.Abbreviation)}";
        }

        /// <summary>
        /// Returns a boolean value as to whether a user's participating entity  matches the id of a support staff
        /// </summary>
        /// <returns>Boolean value indicating whether the participating entity provided is of a support staff entity.</returns>
        public bool IsNatoSupportStaff()
        {
            return GetUserOwner() is SupportStaff;
        }

        /// <summary>
        /// IsDLSS - IsNatoSupportStaff above returns true for DLSS and other groups like IT Support Staff.
        /// We sometimes need to check specifically for DLSS.
        /// </summary>
        /// <returns>True if the instance user is a member of DLSS.</returns>
        public bool IsDLSS()
        {
            const int DlssId = 308;

            var documentOwner = GetUserOwner();
            if (documentOwner is SupportStaff)
            {
                if (documentOwner.Id == DlssId)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Returns a boolean value as to whether a user's <see cref="Status"/> is set to <see cref="Statuses.NATO"/>.
        /// </summary>
        public bool IsNato()
        {
            return Status == Statuses.NATO;
        }

        /// <summary>
        /// Gets a default value for <see cref="Delegation"/>.
        /// </summary>
        /// <returns>Returns a <see cref="User"/>'s nationality where their delegation is not set.</returns>
        public Nation DefaultDelegation => Delegation == null ? Nationality : Delegation;
    }
}
