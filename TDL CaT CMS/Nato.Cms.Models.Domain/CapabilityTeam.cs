using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Models.Domain.Exceptions;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a capability team within the CMS
    /// </summary>
    public class CapabilityTeam : Group
    {
        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected CapabilityTeam()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">Name of the group</param>
        public CapabilityTeam(string name) : base(name)
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="id">Id of the object</param>
        /// <param name="name">Name of the group</param>
        public CapabilityTeam(int id, string name)
            : base(id, name)
        {
        }

        /// <summary>
        /// Collection of configuration items this group manages
        /// </summary>
        private ICollection<ConfigurationItem> m_ConfigurationItems = new Collection<ConfigurationItem>();

        /// <summary>
        /// The configuration items the group is responsible for managing
        /// </summary>
        public virtual ICollection<ConfigurationItem> ConfigurationItems
        {
            get
            {
                return m_ConfigurationItems;
            }
        }

        /// <summary>
        /// Adds a configuration item to the group
        /// </summary>
        /// <param name="item"></param>
        public void AddConfigurationItem(ConfigurationItem item)
        {

            if (item == null)
                throw new ArgumentNullException("item");

            if (!this.Equals(item.Group))
                item.SetGroup(this);

            if (!m_ConfigurationItems.Contains(item))
                m_ConfigurationItems.Add(item);

        }

        /// <summary>
        /// Whether the capability team is in a position to except new document submissions
        /// </summary>
        public override bool AcceptingNewSubmissions()
        {
            return HasCurrentMeeting;
        }
    }
}
