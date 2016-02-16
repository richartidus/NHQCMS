using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents an item that is under configuration management.
    /// </summary>
    /// <remarks>Within NATO this is usually a standards document</remarks>
    public class ConfigurationItem : DataStoreEntityBase
    {
        /// <summary>
        /// Member variable for property<see cref="Abbreviation"/>
        /// </summary>
        private string m_Abbreviation = string.Empty;

        /// <summary>
        /// Member variable for property <see cref="Custodian"/>
        /// </summary>
        private DocumentOwner m_Custodian = default(DocumentOwner);

        private ICollection<ConfigurationItemEdition> m_Editions = new Collection<ConfigurationItemEdition>();

        /// <summary>
        /// Member variable for property <see cref="Group"/>
        /// </summary>
        private CapabilityTeam m_Group = default(CapabilityTeam);

        /// <summary>
        /// Member variable for property <see cref="Name"/>
        /// </summary>
        private string m_Name = string.Empty;

        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected ConfigurationItem()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">Name of the configuration item</param>
        /// <param name="abbreviation">Abbreviated form of the CI</param>
        /// <param name="custodian">Custodian for the CI</param>
        public ConfigurationItem(string name, string abbreviation, Nation custodian)
            : this(default(int), name, abbreviation, custodian)
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="id">DB id for the configuration item</param>
        /// <param name="name">Name of the configuration item</param>
        /// <param name="abbreviation">Abbreviated form of the CI</param>
        /// <param name="custodian">Custodian for the CI</param>
        public ConfigurationItem(int id, string name, string abbreviation, DocumentOwner custodian)
            : base(id)
        {
            Name = name;
            Abbreviation = abbreviation;
            Custodian = custodian;
        }

        /// <summary>
        /// Name of configuration item
        /// </summary>
        public string Name
        {
            get
            {
                return m_Name;
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Name");
                }

                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("Name");
                }

                m_Name = value;
            }
        }

        /// <summary>
        /// Abbreviation for the configuration item
        /// </summary>
        public string Abbreviation
        {
            get
            {
                return m_Abbreviation;
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Abbreviation");
                }

                value = value.Trim();

                if (value == string.Empty)
                {
                    throw new ArgumentException("Abbreviation");
                }

                m_Abbreviation = value;
            }
        }

        /// <summary>
        /// Database id of the custodian
        /// </summary>
        public int CustodianId { get; set; }

        /// <summary>
        /// Customdian of the Configuration item
        /// </summary>
        public virtual DocumentOwner Custodian
        {
            get
            {
                return m_Custodian;
            }

            private set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Configuration must have a custodian", "Custodian");
                }
                else
                {
                    m_Custodian = value;
                }
            }
        }

        /// <summary>
        /// Database id of the group that manages this configuration item
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Group that manages this configuration item
        /// </summary>
        public virtual CapabilityTeam Group
        {
            get { return m_Group; }
            private set { m_Group = value; }
        }

        /// <summary>
        /// Editions of this configuration item
        /// </summary>
        public virtual ICollection<ConfigurationItemEdition> Editions
        {
            get { return m_Editions; }
        }

        public bool Active { get; set; }

        public bool Dormant { get; set; }

        public int CiOrder { get; set; }

        /// <summary>
        /// Adds an edition to the configuration item
        /// </summary>
        /// <param name="edition">Edition to add</param>
        public void AddEdition(ConfigurationItemEdition edition)
        {
            if (edition == null)
            {
                throw new ArgumentNullException("edition");
            }

            if (!m_Editions.Contains(edition))
            {
                m_Editions.Add(edition);
            }

            if (!Equals(edition.ConfigurationItem))
            {
                edition.SetConfigurationItem(this);
            }
        }

        /// <summary>
        /// Sets the capability team this item is configuration managed by
        /// </summary>
        /// <param name="capabilityTeam">Capability Team</param>
        public void SetGroup(CapabilityTeam capabilityTeam)
        {
            if (capabilityTeam == null)
            {
                throw new ArgumentNullException(
                    "Configuration item must be managed by a Capability Team",
                    "capabilityTeam");
            }

            Group = capabilityTeam;
            capabilityTeam.AddConfigurationItem(this);
        }
    }
}
