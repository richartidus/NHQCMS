using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents an item that is under configuration management.
    /// </summary>
    /// <remarks>Within NATO this is usually a standards document.</remarks>
    public class ConfigurationItem : DataStoreEntityBase
    {
        /// <summary>
        /// Maximum length for <see cref="Name"/>.
        /// </summary>
        public const int NameMaxLength = 100;

        /// <summary>
        /// Regex to use when validating <see cref="Name"/>.
        /// </summary>
        public const string NameRegex = "[a-zA-Z0-9\\s\\(\\)\\.\\-/]+";

        /// <summary>
        /// Maximum length for <see cref="Abbreviation"/>.
        /// </summary>
        public const int AbbreviationMaxLength = 10;

        /// <summary>
        /// Regex to use when validating <see cref="Abbreviation"/>.
        /// </summary>
        public const string AbbreviationRegex = "[a-zA-Z0-9\\-]+";

        /// <summary>
        /// Storage for property <see cref="Name"/>.
        /// </summary>
        private string _name;

        /// <summary>
        /// Storage for property <see cref="Abbreviation"/>.
        /// </summary>
        private string _abbreviation;

        /// <summary>
        /// Storage for property <see cref="CustodianUser"/>.
        /// </summary>
        private User _custodianUser;

        /// <summary>
        /// Storage for property <see cref="CustodianNation"/>.
        /// </summary>
        private Nation _custodianNation;

        /// <summary>
        /// Storage for property <see cref="Group"/>.
        /// </summary>
        private Group _group;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationItem"/> class.
        /// </summary>
        /// <param name="name">Name of the configuration item</param>
        /// <param name="abbreviation">Abbreviated form of the CI</param>
        /// <param name="custodianUser">Custodian user for the CI</param>
        /// <param name="custodianNation">Custodian nation for the CI</param>
        public ConfigurationItem(string name, string abbreviation, User custodianUser, Nation custodianNation)
            : this(default(int), name, abbreviation, custodianUser, custodianNation)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationItem"/> class.
        /// </summary>
        /// <param name="id">DB id for the configuration item</param>
        /// <param name="name">Name of the configuration item</param>
        /// <param name="abbreviation">Abbreviated form of the CI</param>
        /// <param name="custodianUser">Custodian user for the CI</param>
        /// <param name="custodianNation">Custodian nation for the CI</param>
        public ConfigurationItem(int id, string name, string abbreviation, User custodianUser, Nation custodianNation)
            : base(id)
        {
            Name = name;
            Abbreviation = abbreviation;
            CustodianUser = custodianUser;
            CustodianNation = custodianNation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationItem"/> class.
        /// </summary>
        /// <remarks>Used by Entity Framework.</remarks>
        protected ConfigurationItem()
        {
        }

        /// <summary>
        /// Gets or sets name of configuration item.
        /// </summary>
        public string Name
        {
            get
            {
                return _name;
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(Name));
                }

                var trimValue = value.Trim();

                if (trimValue == string.Empty)
                {
                    throw new ArgumentException(nameof(Name));
                }

                _name = trimValue;
            }
        }

        /// <summary>
        /// Gets or sets abbreviation for the configuration item.
        /// </summary>
        public string Abbreviation
        {
            get
            {
                return _abbreviation;
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(Abbreviation));
                }

                var trimValue = value.Trim();

                if (trimValue == string.Empty)
                {
                    throw new ArgumentException(nameof(Abbreviation));
                }

                _abbreviation = trimValue;
            }
        }

        /// <summary>
        /// Gets or sets the original Custodian_Id lookup field
        /// </summary>
        public int Custodian_Id { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="User"/> who is the custodian of this <see cref="ConfigurationItem"/>.
        /// </summary>
        public virtual User CustodianUser
        {
            get
            {
                return _custodianUser;
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(CustodianUser), "Configuration must have a custodian");
                }
                else
                {
                    _custodianUser = value;
                }
            }
        }

        /// <summary>
        /// Gets or sets the <see cref="Nation"/> who is the custodian of this <see cref="ConfigurationItem"/>.
        /// </summary>
        public virtual Nation CustodianNation
        {
            get
            {
                return _custodianNation;
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(CustodianNation), "Configuration must have a custodian");
                }
                else
                {
                    _custodianNation = value;
                }
            }
        }

        /// <summary>
        /// Gets or sets the <see cref="Group"/> that manages this configuration item.
        /// </summary>
        public virtual Group Group
        {
            get
            {
                return _group;
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(Group), "Configuration item must be managed by a Capability Team");
                }

                _group = value;
            }
        }

        /// <summary>
        /// Gets or sets the editions of this configuration item.
        /// </summary>
        public virtual ICollection<ConfigurationItemEdition> Editions { get; protected set; } = new Collection<ConfigurationItemEdition>();

        /// <summary>
        /// Gets or sets a value indicating whether this is a sponsored item.
        /// </summary>
        public bool Sponsored { get; set; }
    }
}
