using Nato.Cms.Common;
using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Attribute for Statuses that require a SubStatus.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = true)]
    public class RequiresSubStatusAttribute : Attribute { }

    /// <summary>
    /// Attribute for Statuses that require a Title.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = true)]
    public class RequiresTitleAttribute : Attribute { }

    /// <summary>
    /// Attribute for Statuses that require a Rank.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = true)]
    public class RequiresRankAttribute : Attribute { }

    /// <summary>
    /// Attribute for Statuses that require a NSN/DSN number.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = true)]
    public class RequiresNsnAttribute : Attribute { }

    /// <summary>
    /// Represents a user in the system
    /// </summary>
    public class User : DataStoreEntityBase<User, int>
    {
        /// <summary>
        /// The sector the person belongs to.
        /// </summary>
        public enum Statuses
        {
            [RequiresRank]
            [RequiresNsn]
            Military = 0,
            [RequiresSubStatus]
            [RequiresNsn]
            Government = 1,
            [RequiresSubStatus]
            [RequiresNsn]
            NATO = 2,
            [RequiresTitle]
            Industry = 3
        }

        /// <summary>
        /// The sub sector the person belongs to. Used when sector is set to Government or NATO.
        /// </summary>
        public enum SubStatuses
        {
            [RequiresRank]
            Military = 0,
            [RequiresTitle]
            Civilian = 1
        }

        /// <summary>
        /// Maximum length for fields that store names.
        /// </summary>
        public const int NAME_MAX_LENGTH = 50;

        /// <summary>
        /// Maximum length for fields that store phone numbers.
        /// </summary>
        public const int PHONE_MAX_LENGTH = 14;

        /// <summary>
        /// Maximum length for fields that store NSN/DSN numbers.
        /// </summary>
        public const int NSN_MAX_LENGTH = 8;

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
        private const string VALID_EMAIL_CHARACTERS_REGULAR_EXPRESSION = @"[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?";

        /// <summary>
        /// Regular expression for international phone numbers, using format from:
        /// https://www.safaribooksonline.com/library/view/regular-expressions-cookbook/9781449327453/ch04s03.html
        /// </summary>
        public const string VALID_PHONE_CHARACTERS_REGULAR_EXPRESSION = @"^(?:[0-9] ?){6,14}[0-9]$";

        /// <summary>
        /// Regular expression for removing whitespace.
        /// </summary>
        private const string REMOVE_WHITESPACE_REGULAR_EXPRESSION = @"\s+";

        /// <summary>
        /// Member variable for <see cref="AspNetMembershipId"/> property
        /// </summary>
        private Guid m_AspNetMembershipId;

        /// <summary>
        /// Member variable for <see cref="LastName"/> property
        /// </summary>
        private string m_LastName = string.Empty;

        /// <summary>
        /// Member variable for <see cref="FirstName"/> property
        /// </summary>
        private string m_FirstName = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Status"/> property
        /// </summary>
        private Statuses m_Status;

        /// <summary>
        /// Member variable for <see cref="SubStatus"/> property
        /// </summary>
        private SubStatuses? m_SubStatus;

        /// <summary>
        /// Member variable for <see cref="Organisation"/> property
        /// </summary>
        private string m_Organisation = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Position"/> property
        /// </summary>
        private string m_Position = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Email"/> property
        /// </summary>
        private string m_Email = string.Empty;

        /// <summary>
        /// Member variable for <see cref="AdditionalEmail"/> property
        /// </summary>
        private string m_AdditionalEmail = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Phone"/> property
        /// </summary>
        private string m_Phone = string.Empty;

        /// <summary>
        /// Member variable for <see cref="NsnDsn"/> property
        /// </summary>
        private string m_NsnDsn = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Fax"/> property
        /// </summary>
        private string m_Fax = string.Empty;

        /// <summary>
        /// Member variable for <see cref="AdditionalAddressInfo"/> property
        /// </summary>
        private string m_AdditionalAddressInfo = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Street"/> property
        /// </summary>
        private string m_Street = string.Empty;

        /// <summary>
        /// Member variable for <see cref="HouseNo"/> property
        /// </summary>
        private string m_HouseNo = string.Empty;

        /// <summary>
        /// Member variable for <see cref="City"/> property
        /// </summary>
        private string m_City = string.Empty;

        /// <summary>
        /// Member variable for <see cref="ZipCode"/> property
        /// </summary>
        private string m_ZipCode = string.Empty;

        /// <summary>
        /// Member variable for <see cref="State"/> property
        /// </summary>
        private string m_State = string.Empty;

        /// <summary>
        /// Member variable for <see cref="SuperUser"/> property
        /// </summary>
        private bool m_SuperUser = false;

        /// <summary>
        /// Member variable for <see cref="CreationToken"/> property
        /// </summary>
        private string m_CreationToken = string.Empty;

        /// <summary>
        /// The ID of the users account in ASP .NET Membership (which is used by Extranet Collaboration Manager).
        /// </summary>
        public Guid AspNetMembershipId
        {
            get { return m_AspNetMembershipId; }
            set { m_AspNetMembershipId = value; }
        }

        /// <summary>
        /// The last name of the user
        /// </summary>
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

                var regex = new Regex(CommonRegex.ALPHA_SPACE_HYPHEN_REGULAR_EXPRESSION);
                if (!regex.IsMatch(value))
                {
                    throw new ArgumentException("Last Name contains invalid characters.");
                }

                m_LastName = value;
            }
        }

        /// <summary>
        /// The first name of the user
        /// </summary>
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

                var regex = new Regex(CommonRegex.ALPHA_SPACE_HYPHEN_REGULAR_EXPRESSION);
                if (!regex.IsMatch(value))
                {
                    throw new ArgumentException("First Name contains invalid characters.");
                }

                m_FirstName = value;
            }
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
        /// The organisation the user belongs to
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

                var regex = new Regex(CommonRegex.ALPHA_NUMERIC_SPECIAL_CHARACTERS_REGULAR_EXPRESSION);
                if (!regex.IsMatch(value))
                {
                    throw new ArgumentException("Organisation contains invalid characters.");
                }

                m_Organisation = value;
            }
        }

        /// <summary>
        /// The users position or job within their organisation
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

                var regex = new Regex(CommonRegex.ALPHA_NUMERIC_SPECIAL_CHARACTERS_REGULAR_EXPRESSION);
                if (!regex.IsMatch(value))
                {
                    throw new ArgumentException("Position contains invalid characters.");
                }

                m_Position = value;
            }
        }

        /// <summary>
        /// The users email address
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
        /// The users additional email address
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
        /// The users phone number in international format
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

                value = value.Replace(" ", "").Replace("+", "");

                var regex = new Regex(VALID_PHONE_CHARACTERS_REGULAR_EXPRESSION);
                if (!regex.IsMatch(value))
                {
                    throw new ArgumentException("Phone contains invalid characters.");
                }

                m_Phone = value;
            }
        }

        /// <summary>
        /// The users NSN/DSN number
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
                    whitespaceRegex.Replace(value, "");

                    if (value.Length > NSN_MAX_LENGTH)
                    {
                        throw new ArgumentException("NSN / DSN cannot exceed " + NSN_MAX_LENGTH + " characters.");
                    }

                    var regex = new Regex(CommonRegex.NUMERIC_SPACE_REGULAR_EXPRESSION);
                    if (!regex.IsMatch(value))
                    {
                        throw new ArgumentException("NSN / DSN contains invalid characters.");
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
        /// The users fax number, in international format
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

                    value = value.Replace(" ", "").Replace("+", "");

                    if (value.Length > PHONE_MAX_LENGTH)
                    {
                        throw new ArgumentException("Fax cannot exceed " + PHONE_MAX_LENGTH + " characters.");
                    }

                    var regex = new Regex(VALID_PHONE_CHARACTERS_REGULAR_EXPRESSION);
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
        /// Additional information about the users address
        /// </summary>
        public string AdditionalAddressInfo
        {
            get { return m_AdditionalAddressInfo; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    value = value.Trim();

                    if (value.Length > ADDRESS_MAX_LENGTH)
                    {
                        throw new ArgumentException("Additional Address Info cannot exceed " + ADDRESS_MAX_LENGTH + " characters.");
                    }

                    var regex = new Regex(CommonRegex.ALPHA_NUMERIC_SPECIAL_CHARACTERS_REGULAR_EXPRESSION);
                    if (!regex.IsMatch(value))
                    {
                        throw new ArgumentException("Additional Address Info contains invalid characters.");
                    }
                }
                else
                {
                    value = null;
                }

                m_AdditionalAddressInfo = value;
            }
        }

        /// <summary>
        /// The users street address
        /// </summary>
        public string Street
        {
            get { return m_Street; }
            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("Street cannot be empty.");
                }

                if (value.Length > ADDRESS_MAX_LENGTH)
                {
                    throw new ArgumentException("Street cannot exceed " + ADDRESS_MAX_LENGTH + " characters.");
                }

                var regex = new Regex(CommonRegex.ALPHA_NUMERIC_SPECIAL_CHARACTERS_REGULAR_EXPRESSION);
                if (!regex.IsMatch(value))
                {
                    throw new ArgumentException("Street contains invalid characters.");
                }

                m_Street = value;
            }
        }

        /// <summary>
        /// The users house number
        /// </summary>
        public string HouseNo
        {
            get { return m_HouseNo; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    value = value.Trim();

                    if (value.Length > ADDRESS_MAX_LENGTH)
                    {
                        throw new ArgumentException("House Number cannot exceed " + ADDRESS_MAX_LENGTH + " characters.");
                    }

                    var regex = new Regex(CommonRegex.ALPHA_NUMERIC_SPACE_REGULAR_EXPRESSION);
                    if (!regex.IsMatch(value))
                    {
                        throw new ArgumentException("House Number contains invalid characters.");
                    }
                }

                m_HouseNo = value;
            }
        }

        /// <summary>
        /// The city the user lives in
        /// </summary>
        public string City
        {
            get { return m_City; }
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

                var regex = new Regex(CommonRegex.ALPHA_NUMERIC_SPECIAL_CHARACTERS_REGULAR_EXPRESSION);
                if (!regex.IsMatch(value))
                {
                    throw new ArgumentException("City contains invalid characters.");
                }

                m_City = value;
            }
        }

        /// <summary>
        /// The zip code of the users address
        /// </summary>
        public string ZipCode
        {
            get { return m_ZipCode; }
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

                var regex = new Regex(CommonRegex.ALPHA_NUMERIC_SPECIAL_CHARACTERS_REGULAR_EXPRESSION);
                if (!regex.IsMatch(value))
                {
                    throw new ArgumentException("ZIP Code contains invalid characters.");
                }

                m_ZipCode = value;
            }
        }

        /// <summary>
        /// The state of the users address
        /// </summary>
        public string State
        {
            get { return m_State; }
            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("State cannot be empty.");
                }

                if (value.Length > ADDRESS_MAX_LENGTH)
                {
                    throw new ArgumentException("State cannot exceed " + ADDRESS_MAX_LENGTH + " characters.");
                }

                var regex = new Regex(CommonRegex.ALPHA_SPACE_REGULAR_EXPRESSION);
                if (!regex.IsMatch(value))
                {
                    throw new ArgumentException("State contains invalid characters.");
                }

                m_State = value;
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
        /// The NATO rank (or title) the user has
        /// </summary>
        public virtual NatoRankTitle NatoRankTitle { get; set; }

        /// <summary>
        /// The users nationality
        /// </summary>
        public virtual Nation Nationality { get; set; }

        /// <summary>
        /// The users country for their address
        /// </summary>
        public virtual Nation Country { get; set; }

        //constructor for EF
        public User() { }

        /// <summary>
        /// constructor
        /// </summary>
        /// <param name="id"></param>
        public User(int id) : base(id) { }
    }
}
