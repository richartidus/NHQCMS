using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
        /// Storage for property <see cref="DocumentOwner"/>.
        /// </summary>
        private DocumentOwner _documentOwner;

        /// <summary>
        /// Storage for property <see cref="Account"/>.
        /// </summary>
        private Account _custodian;

        /// <summary>
        /// Storage for property <see cref="Group"/>.
        /// </summary>
        private Group _group;

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationItem"/> class.
        /// </summary>
        /// <param name="name">Name of the configuration item</param>
        /// <param name="abbreviation">Abbreviated form of the CI</param>
        /// <param name="documentOwner">Document owner custodian for the CI</param>
        /// <param name="custodian">User custodian for the CI</param>
        public ConfigurationItem(string name, string abbreviation, DocumentOwner documentOwner, Account custodian)
            : this(default(int), name, abbreviation, documentOwner, custodian)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConfigurationItem"/> class.
        /// </summary>
        /// <param name="id">DB id for the configuration item</param>
        /// <param name="name">Name of the configuration item</param>
        /// <param name="abbreviation">Abbreviated form of the CI</param>
        /// <param name="documentOwner">Document owner custodian for the CI</param>
        /// <param name="custodian">User custodian for the CI</param>
        public ConfigurationItem(int id, string name, string abbreviation, DocumentOwner documentOwner, Account custodian)
            : base(id)
        {
            Name = name;
            Abbreviation = abbreviation;
            DocumentOwner = documentOwner;
            Custodian = custodian;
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
        /// Gets or sets the document owner of the configuration item.
        /// </summary>
        public virtual DocumentOwner DocumentOwner
        {
            get
            {
                return _documentOwner;
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(DocumentOwner), "Configuration must have a document owner");
                }
                else
                {
                    _documentOwner = value;
                }
            }
        }

        /// <summary>
        /// Gets or sets the custodian <see cref="Account"/> of the configuration item.
        /// </summary>
        public virtual Account Custodian
        {
            get
            {
                return _custodian;
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(Custodian), "Configuration must have a custodian");
                }
                else
                {
                    _custodian = value;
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
