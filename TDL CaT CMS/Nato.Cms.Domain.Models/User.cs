using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a user in the system
    /// </summary>
    public class User : DataStoreEntityBase
    {
        /// <summary>
        /// The types of NATO organisations; used on the request access form.
        /// </summary>
        public enum NatoOrganisations
        {
            NHQC3S = -1,

            Other = 0
        }

        /// <summary>
        /// The sector the person belongs to.
        /// </summary>
        public enum Statuses
        {
            National = 1,

            NATO = 2,

            Industry = 3
        }

        /// <summary>
        /// The sub sector the person belongs to. Used when sector is set to National or NATO.
        /// </summary>
        public enum SubStatuses
        {
            Military = 0,

            Civilian = 1
        }

        /// <summary>
        /// Maximum length for fields that store names.
        /// </summary>
        public const int NAME_MAX_LENGTH = 50;

        /// <summary>
        /// Maximum length for fields that store phone numbers.
        /// </summary>
        public const int PHONE_MAX_LENGTH = 20;

        /// <summary>
        /// Maximum length for fields that store address information.
        /// </summary>
        public const int ADDRESS_MAX_LENGTH = 200;

        /// <summary>
        /// Regular expression to validate for Alpha-Num-Spec
        /// </summary>
        private const string VALID_ALPHANUMSPEC_CHARACTERS_REGULAR_EXPRESSION = @"^[A-Za-z0-9.\s\-]+$";

        /// <summary>
        /// Regular expression to validate for Alpha-Space
        /// </summary>
        private const string VALID_ALPHASPACE_CHARACTERS_REGULAR_EXPRESSION = @"^[A-Za-z\s]+$";

        /// <summary>
        /// Regular expression to validate for Num-Spec
        /// </summary>
        private const string VALID_NUMSPEC_CHARACTERS_REGULAR_EXPRESSION = @"^[0-9\s\-]+$";

        /// <summary>
        /// Regular expression for emails, using format from: http://stackoverflow.com/questions/16167983/best-regular-expression-for-email-validation-in-c-sharp
        /// </summary>
        private const string VALID_EMAIL_CHARACTERS_REGULAR_EXPRESSION =
            @"[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?\.)+[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?";

        /// <summary>
        /// Regular expression for removing whitespace.
        /// </summary>
        private const string REMOVE_WHITESPACE_REGULAR_EXPRESSION = @"\s+";

        /// <summary>
        /// Member variable for <see cref="AdditionalEmail"/> property
        /// </summary>
        private string m_AdditionalEmail;

        /// <summary>
        /// Member variable for <see cref="AddressLine1"/> property
        /// </summary>
        private string m_AddressLine1;

        /// <summary>
        /// Member variable for <see cref="AddressLine2"/> property
        /// </summary>
        private string m_AddressLine2;

        /// <summary>
        /// Member variable for <see cref="AddressLine3"/> property
        /// </summary>
        private string m_AddressLine3;

        /// <summary>
        /// Member variable for <see cref="AspNetMembershipId"/> property
        /// </summary>
        private Guid? m_AspNetMembershipId;

        /// <summary>
        /// Member variable for <see cref="City"/> property
        /// </summary>
        private string m_City = string.Empty;

        /// <summary>
        /// Member variable for <see cref="CreationToken"/> property
        /// </summary>
        private string m_CreationToken;

        /// <summary>
        /// Member variable for <see cref="Email"/> property
        /// </summary>
        private string m_Email = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Fax"/> property
        /// </summary>
        private string m_Fax;

        /// <summary>
        /// Member variable for <see cref="FirstName"/> property
        /// </summary>
        private string m_FirstName = string.Empty;

        /// <summary>
        /// Member variable for <see cref="LastName"/> property
        /// </summary>
        private string m_LastName = string.Empty;

        /// <summary>
        /// Member variable for <see cref="NsnDsn"/> property
        /// </summary>
        private string m_NsnDsn;

        /// <summary>
        /// Member variable for <see cref="Organisation"/> property
        /// </summary>
        private string m_Organisation = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Phone"/> property
        /// </summary>
        private string m_Phone = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Position"/> property
        /// </summary>
        private string m_Position = string.Empty;

        /// <summary>
        /// Member variable for <see cref="State"/> property
        /// </summary>
        private string m_State;

        /// <summary>
        /// Member variable for <see cref="Status"/> property
        /// </summary>
        private Statuses m_Status;

        /// <summary>
        /// Member variable for <see cref="SubStatus"/> property
        /// </summary>
        private SubStatuses? m_SubStatus;

        /// <summary>
        /// Member variable for <see cref="SuperUser"/> property
        /// </summary>
        private bool m_SuperUser = false;

        /// <summary>
        /// Member variable for <see cref="ZipCode"/> property
        /// </summary>
        private string m_ZipCode = string.Empty;

        /// <summary>
        /// Constructor for Mock
        /// </summary>
        public User()
        {
        }

        /// <summary>
        /// constructor
        /// </summary>
        /// <param name="id"></param>
        public User(int id)
            : base(id)
        {
        }

        /// <summary>
        /// The ID of the users account in ASP .NET Membership (which is used by Extranet Collaboration Manager).
        /// </summary>
        public Guid? AspNetMembershipId
        {
            get { return m_AspNetMembershipId; }
            set { m_AspNetMembershipId = value; }
        }

        /// <summary>
        /// The last name of the user.
        /// </summary>
        [DisplayName("Last Name")]
        public string LastName
        {
            get
            {
                return m_LastName;
            }

            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("Last Name cannot be empty.");
                }

                if (value.Length > NAME_MAX_LENGTH)
                {
                    throw new ArgumentException("Last name cannot exceed " + NAME_MAX_LENGTH + " characters.");
                }

                m_LastName = value;
            }
        }

        /// <summary>
        /// The first name of the user.
        /// </summary>
        [DisplayName("First Name")]
        public string FirstName
        {
            get
            {
                return m_FirstName;
            }

            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("First Name cannot be empty.");
                }

                if (value.Length > NAME_MAX_LENGTH)
                {
                    throw new ArgumentException("First name cannot exceed " + NAME_MAX_LENGTH + " characters.");
                }

                m_FirstName = value;
            }
        }

        /// <summary>
        /// The users full name.
        /// </summary>
        public string FullName
        {
            get { return string.Format("{0} {1}", FirstName, LastName); }
        }

        /// <summary>
        /// The status the user belongs to.
        /// </summary>
        public Statuses Status
        {
            get { return m_Status; }
            set { m_Status = value; }
        }

        /// <summary>
        /// The sub status the user has within their main status (e.g. Military or Civilian).
        /// </summary>
        public SubStatuses? SubStatus
        {
            get { return m_SubStatus; }
            set { m_SubStatus = value; }
        }

        /// <summary>
        /// The organisation the user belongs to.
        /// </summary>
        public string Organisation
        {
            get
            {
                return m_Organisation;
            }

            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("Organisation cannot be empty.");
                }

                if (value.Length > NAME_MAX_LENGTH)
                {
                    throw new ArgumentException("Organisation cannot exceed " + NAME_MAX_LENGTH + " characters.");
                }

                m_Organisation = value;
            }
        }

        /// <summary>
        /// The users position within their company.
        /// </summary>
        public string Position
        {
            get
            {
                return m_Position;
            }

            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("Position cannot be empty.");
                }

                if (value.Length > NAME_MAX_LENGTH)
                {
                    throw new ArgumentException("Position cannot exceed " + NAME_MAX_LENGTH + " characters.");
                }

                m_Position = value;
            }
        }

        /// <summary>
        /// The email address of the user.
        /// </summary>
        public string Email
        {
            get
            {
                return m_Email;
            }

            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("Email cannot be empty.");
                }

                var regex = new Regex(VALID_EMAIL_CHARACTERS_REGULAR_EXPRESSION);
                if (!regex.IsMatch(value))
                {
                    throw new ArgumentException("Email contains invalid characters.");
                }

                m_Email = value;
            }
        }

        /// <summary>
        /// The additional email address of the user.
        /// </summary>
        public string AdditionalEmail
        {
            get
            {
                return m_AdditionalEmail;
            }

            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    value = value.Trim();
                    var regex = new Regex(VALID_EMAIL_CHARACTERS_REGULAR_EXPRESSION);
                    if (!regex.IsMatch(value))
                    {
                        throw new ArgumentException("Additional Email contains invalid characters.");
                    }
                }
                else
                {
                    value = null;
                }

                m_AdditionalEmail = value;
            }
        }

        /// <summary>
        /// The users phone number in international format.
        /// </summary>
        public string Phone
        {
            get
            {
                return m_Phone;
            }

            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("Phone cannot be empty.");
                }

                if (value.Length > PHONE_MAX_LENGTH)
                {
                    throw new ArgumentException("Phone cannot exceed " + PHONE_MAX_LENGTH + " characters.");
                }

                value = value.Replace(" ", string.Empty).Replace("+", string.Empty);

                var regex = new Regex(CommonRegex.NUMERIC_SPACE_REGULAR_EXPRESSION);
                if (!regex.IsMatch(value))
                {
                    throw new ArgumentException("Phone contains invalid characters.");
                }

                m_Phone = value;
            }
        }

        /// <summary>
        /// The <see cref="Phone"/> property formatted with the + symbol at the start.
        /// </summary>
        public string FormattedPhone
        {
            get { return string.Format("+{0}", Phone); }
        }

        /// <summary>
        /// The users NSN/DSN number.
        /// </summary>
        public string NsnDsn
        {
            get
            {
                return m_NsnDsn;
            }

            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    var whitespaceRegex = new Regex(REMOVE_WHITESPACE_REGULAR_EXPRESSION);
                    whitespaceRegex.Replace(value, string.Empty);

                    if (value.Length > PHONE_MAX_LENGTH)
                    {
                        throw new ArgumentException(
                            "NATO Communications Network cannot exceed " + PHONE_MAX_LENGTH + " characters.");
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

                m_NsnDsn = value;
            }
        }

        /// <summary>
        /// The users fax number, in international format.
        /// </summary>
        public string Fax
        {
            get
            {
                return m_Fax;
            }

            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    value = value.Trim();

                    value = value.Replace(" ", string.Empty).Replace("+", string.Empty);

                    if (value.Length > PHONE_MAX_LENGTH)
                    {
                        throw new ArgumentException("Fax cannot exceed " + PHONE_MAX_LENGTH + " characters.");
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

                m_Fax = value;
            }
        }

        /// <summary>
        /// The 1st line of the users address.
        /// </summary>
        public string AddressLine1
        {
            get
            {
                return m_AddressLine1;
            }

            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    value = value.Trim();

                    if (value.Length > ADDRESS_MAX_LENGTH)
                    {
                        throw new ArgumentException(
                            "Address Line 1 cannot exceed " + ADDRESS_MAX_LENGTH + " characters.");
                    }
                }
                else
                {
                    value = null;
                }

                m_AddressLine1 = value;
            }
        }

        /// <summary>
        /// The 2nd line of the users address.
        /// </summary>
        public string AddressLine2
        {
            get
            {
                return m_AddressLine2;
            }

            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    value = value.Trim();

                    if (value.Length > ADDRESS_MAX_LENGTH)
                    {
                        throw new ArgumentException(
                            "Address Line 2 cannot exceed " + ADDRESS_MAX_LENGTH + " characters.");
                    }
                }
                else
                {
                    value = null;
                }

                m_AddressLine2 = value;
            }
        }

        /// <summary>
        /// The 3rd line of the users address.
        /// </summary>
        public string AddressLine3
        {
            get
            {
                return m_AddressLine3;
            }

            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    value = value.Trim();

                    if (value.Length > ADDRESS_MAX_LENGTH)
                    {
                        throw new ArgumentException(
                            "Address Line 3 cannot exceed " + ADDRESS_MAX_LENGTH + " characters.");
                    }
                }
                else
                {
                    value = null;
                }

                m_AddressLine3 = value;
            }
        }

        /// <summary>
        /// The city the user lives in
        /// </summary>
        public string City
        {
            get
            {
                return m_City;
            }

            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("City cannot be empty.");
                }

                if (value.Length > ADDRESS_MAX_LENGTH)
                {
                    throw new ArgumentException("City cannot exceed " + ADDRESS_MAX_LENGTH + " characters.");
                }

                m_City = value;
            }
        }

        /// <summary>
        /// The state of the users address.
        /// </summary>
        public string State
        {
            get
            {
                return m_State;
            }

            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    value = value.Trim();

                    if (value.Length > ADDRESS_MAX_LENGTH)
                    {
                        throw new ArgumentException("State cannot exceed " + ADDRESS_MAX_LENGTH + " characters.");
                    }
                }
                else
                {
                    value = null;
                }

                m_State = value;
            }
        }

        /// <summary>
        /// The zip code of the users address.
        /// </summary>
        public string ZipCode
        {
            get
            {
                return m_ZipCode;
            }

            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("ZIP Code cannot be empty.");
                }

                if (value.Length > ADDRESS_MAX_LENGTH)
                {
                    throw new ArgumentException("ZIP Code cannot exceed " + ADDRESS_MAX_LENGTH + " characters.");
                }

                m_ZipCode = value;
            }
        }

        /// <summary>
        /// Whether the user has Super User privileges or not.
        /// </summary>
        public bool SuperUser
        {
            get { return m_SuperUser; }
            set { m_SuperUser = value; }
        }

        /// <summary>
        /// Token used when creating a user account.
        /// </summary>
        public string CreationToken
        {
            get { return m_CreationToken; }
            set { m_CreationToken = value; }
        }

        /// <summary>
        /// Gets the NATO organisation the user is associated with (if any).
        /// </summary>
        public NatoOrganisations? NatoOrganisation
        {
            get
            {
                NatoOrganisations? natoOrganisation = null;

                if (AssociatedBody != null)
                {
                    natoOrganisation = NatoOrganisations.Other;
                }

                if (AssociatedBody is SupportStaff)
                {
                    natoOrganisation = NatoOrganisations.NHQC3S;
                }

                return natoOrganisation;
            }
        }

        /// <summary>
        /// The NATO rank (or title) the user has.
        /// </summary>
        public virtual NatoRankTitle NatoRankTitle { get; set; }

        /// <summary>
        /// The users nationality.
        /// </summary>
        public virtual Nation Nationality { get; set; }

        /// <summary>
        /// The users country for their address.
        /// </summary>
        public virtual Nation Country { get; set; }

        /// <summary>
        /// The participating entity the user is associated with.
        /// </summary>
        public virtual DocumentOwner AssociatedBody { get; set; }

        /// <summary>
        /// The NATO agency the user is a part of (if any).
        /// </summary>
        public virtual NatoAgency NatoAgency { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="OfficeSymbol"/> for the user when working with an <see cref="ImsDocument"/>.
        /// </summary>
        public virtual OfficeSymbol OfficeSymbol { get; set; }

        /// <summary>
        /// The accounts that belong to the user.
        /// </summary>
        public virtual ICollection<Account> Accounts { get; set; }

        /// <summary>
        /// Gets the users participating entity.
        /// </summary>
        /// <returns>The associated body if they have one, otherwise returns their nationality.</returns>
        public DocumentOwner GetParticipatingEntity()
        {
            var participatingEntity = default(DocumentOwner);

            if (AssociatedBody == null)
            {
                participatingEntity = Nationality;
            }
            else
            {
                participatingEntity = AssociatedBody;
            }

            return participatingEntity;
        }

        /// <summary>
        /// To strings the user
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return string.Format("{0} {1} {2}, {3}", NatoRankTitle.Name, FirstName, LastName, Nationality.Abbreviation);
        }

        /// <summary>
        /// Returns a boolean value as to whether a user's participating entity  matches the id of a support staff
        /// </summary>
        /// <returns>Boolean value indicating whether the participating entity provided is of a support staff entity.</returns>
        public bool IsNatoHqStaff()
        {
            return GetParticipatingEntity() is SupportStaff;
        }

        /// <summary>
        /// Gets or Sets the MilitaryService.
        /// </summary>
        public virtual MilitaryService MilitaryService { get; set; }
    }
}
