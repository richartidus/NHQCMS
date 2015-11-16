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
        /// Member variable for <see cref="Meetings"/>.
        /// </summary>
        private ICollection<Meeting> m_meetings = new Collection<Meeting>();

        /// <summary>
        /// Collection of configuration items this group manages
        /// </summary>
        private ICollection<ConfigurationItem> m_ConfigurationItems = new Collection<ConfigurationItem>();

        /// <summary>
        /// ID of the groups support staff. Used by EF for navigation.
        /// </summary>
        public int? SupportStaffId { get; set; }

        /// <summary>
        /// The support staff for the group.
        /// </summary>
        public virtual SupportStaff SupportStaff { get; set; }

        /// <summary>
        /// Meetings that are run by the group.
        /// </summary>
        public virtual ICollection<Meeting> Meetings
        {
            get { return m_meetings; }
            set { m_meetings = value; }
        }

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
        /// The current meeting for the group.
        /// </summary>
        /// <exception cref="NoCurrentMeetingException">Thrown if the group does not have a current meeting.</exception>
        public Meeting CurrentMeeting
        {
            get
            {
                var currentMeeting = GetCurrentMeeting();

                if (currentMeeting == null)
                {
                    throw new NoCurrentMeetingException(string.Format("{0} does not have a current meeting.", Name));
                }

                return currentMeeting;
            }
        }

        /// <summary>
        /// Whether the group has an active current meeting.
        /// </summary>
        public bool HasCurrentMeeting
        {
            get
            {
                return GetCurrentMeeting() != null;
            }
        }

        /// <summary>
        /// Gets the current meeting for the group.
        /// </summary>
        /// <returns>The current meeting for the group, or null if there isn't one.</returns>
        private Meeting GetCurrentMeeting()
        {
            return Meetings
                    .Where(meeting => meeting.End >= DateTime.Now.Date && meeting.Status == MeetingStatus.Open)
                    .OrderBy(meeting => meeting.End)
                    .FirstOrDefault();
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
