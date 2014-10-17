using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a new user who is requesting access to the system
    /// </summary>
    public class UserRegistration : DataStoreEntityBase<UserRegistration, int>
    {
        /// <summary>
        /// Member variable for <see cref="FirstName"/> property
        /// </summary>
        private string m_FirstName = string.Empty;

        /// <summary>
        /// Member variable for <see cref="LastName"/> property
        /// </summary>
        private string m_LastName = string.Empty;

        /// <summary>
        /// Member variable for <see cref="NatoRankTitle"/> property
        /// </summary>
        private string m_NatoRankTitle = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Service"/> property
        /// </summary>
        private string m_Service = string.Empty;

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
        /// Member variable for <see cref="Zip"/> property
        /// </summary>
        private string m_Zip = string.Empty;

        /// <summary>
        /// Member variable for <see cref="State"/> property
        /// </summary>
        private string m_State = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Country"/> property
        /// </summary>
        private string m_Country = string.Empty;

        /// <summary>
        /// Navigation to Group this potential user belongs to
        /// </summary>
        public virtual Group Group { get; set; }

        /// <summary>
        /// Navigation to the Nation this potential user belongs to
        /// </summary>
        public virtual Nation Nationality { get; set; }

        /// <summary>
        /// The NATO Rank or Title of the user requesting access
        /// </summary>
        public string NatoRankTitle
        {
            get
            {
                return m_NatoRankTitle;
            }
            set
            {
                value = value.Trim();

                var regex = new Regex(@"^[a-zA-Z0-9\-]*$");
                if (!regex.IsMatch(value))
                {
                    throw new ArgumentException("NATO Rank or Title contains invalid characters.");
                }

                m_NatoRankTitle = value;
            }
        }

        /// <summary>
        /// Last name of the user requesting access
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

                if (!value.All(Char.IsLetter))
                {
                    throw new ArgumentException("Last Name contains invalid characters.");
                }

                m_LastName = value;
            }
        }

        /// <summary>
        /// First name of the user requesting access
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

                if (!value.All(Char.IsLetter))
                {
                    throw new ArgumentException("First Name contains invalid characters.");
                }

                m_FirstName = value;
            }
        }

        /// <summary>
        /// Service the user requesting access belongs to
        /// </summary>
        public string Service
        {
            get
            {
                return m_Service;
            }
            set
            {
                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("Service cannot be empty.");
                }

                var regex = new Regex(@"^[a-zA-Z\s]*$");
                if (!regex.IsMatch(value))
                {
                    throw new ArgumentException("Service contains invalid characters.");
                }

                m_Service = value;
            }
        }
    }
}
