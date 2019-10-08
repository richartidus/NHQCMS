using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a group.
    /// </summary>
    public class Group : DataStoreEntityBase
    {
        /// <summary>
        /// Only return Meetings on or after this date.
        /// </summary>
        private readonly DateTime _meetingDateTimeCutoff = new DateTime(2011, 10, 16);

        /// <summary>
        /// Storage for the <see cref="Name"/> property.
        /// </summary>
        private string _name = string.Empty;

        /// <summary>
        /// Storage for the <see cref="FullName"/> property.
        /// </summary>
        private string _fullName;

        /// <summary>
        /// Storage for the <see cref="Parent"/> property.
        /// </summary>
        private Group _parent;

        /// <summary>
        /// Initializes a new instance of the <see cref="Group"/> class.
        /// </summary>
        /// <param name="name">Name of the <see cref="Group"/></param>
        public Group(string name)
            : this(name, default(int))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Group"/> class.
        /// </summary>
        /// <param name="name">Name of the <see cref="Group"/></param>
        /// <param name="id">Identifier of the <see cref="Group"/></param>
        public Group(string name, int id)
            : base(id)
        {
            Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Group"/> class.
        /// </summary>
        /// <remarks>Used by Entity Framework.</remarks>
        protected Group()
        {
        }

        /// <summary>
        /// Gets or sets name of the <see cref="Group"/>.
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
                    throw new ArgumentNullException("Name");
                }

                var trimValue = value.Trim();

                if (trimValue == string.Empty)
                {
                    throw new ArgumentException("Name cannot be empty", "Name");
                }

                _name = trimValue;
            }
        }

        /// <summary>
        /// Gets or sets full name of the <see cref="Group"/>.
        /// </summary>
        public string FullName
        {
            get
            {
                return _fullName;
            }

            set
            {
                var trimValue = value?.Trim();

                _fullName = trimValue;
            }
        }

        /// <summary>
        /// Gets or sets the type of this <see cref="Group"/>.
        /// </summary>
        public GroupType GroupType { get; set; }

        /// <summary>
        /// Gets or sets the prefix that will be used in the generation of document numbers for the <see cref="Group"/>.
        /// </summary>
        public string DocumentPrefix { get; set; }

        /// <summary>
        /// Gets or sets the path to the <see cref="Group"/>'s logo.
        /// </summary>
        public string GroupLogoLocation { get; set; }

        /// <summary>
        /// Gets or sets the navigation property to the <see cref="SupportStaff"/> for the <see cref="Group"/>.
        /// </summary>
        public virtual SupportStaff SupportStaff { get; set; }

        /// <summary>
        /// Gets or sets the navigation property to the parent <see cref="Group"/>.
        /// </summary>
        public virtual Group Parent
        {
            get
            {
                return _parent;
            }

            set
            {
                // Ensure the parent is being changed.
                if (_parent != value)
                {
                    // Check that we do not parent ourselves.
                    if (Equals(value))
                    {
                        throw new ArgumentException("Cannot set parent as self", nameof(Parent));
                    }
                    else if (value != null)
                    {
                        // Ensure that the new parent does not cause a parent cycle!
                        value.RecursiveParentageCheck(new List<Group> { this });
                    }

                    // Set the new parent.
                    _parent = value;
                }
            }
        }

        /// <summary>
        /// Gets or sets gets the navigation property to the <see cref="Group"/>s that this <see cref="Group"/> is a parent to.
        /// </summary>
        public virtual ICollection<Group> Children { get; protected set; } = new List<Group>();

        /// <summary>
        /// Gets or sets the navigation property to the <see cref="Account"/>s that belong to this <see cref="Group"/>.
        /// </summary>
        public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();

        /// <summary>
        /// Gets or sets the navigation property to the <see cref="Meeting"/>s that belong to this <see cref="Group"/>.
        /// </summary>
        public virtual ICollection<Meeting> Meetings { get; set; } = new Collection<Meeting>();

        /// <summary>
        /// Gets or sets the navigation property to the <see cref="ConfigurationItem"/>s that belong to this <see cref="Group"/>.
        /// </summary>
        public virtual ICollection<ConfigurationItem> ConfigurationItems { get; protected set; } = new Collection<ConfigurationItem>();

        /// <summary>
        /// Gets or sets the navigation property to the <see cref="Document"/>s that belong to this <see cref="Group"/>.
        /// </summary>
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();

        /// <summary>
        /// Gets or sets the navigation property to the <see cref="Ac322Document "/>s that belong to this <see cref="Group"/>.
        /// </summary>
        public virtual ICollection<Ac322Document> Ac322Documents { get; set; } = new List<Ac322Document>();

        /// <summary>
        /// Gets a value indicating whether whether the group has an active current meeting.
        /// </summary>
        public bool HasCurrentMeeting
        {
            get { return GetCurrentMeeting() != null; }
        }

        /// <summary>
        /// Gets the current meeting for the group.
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
        /// Returns all the open and closed meetings for this Group.
        /// </summary>
        /// <returns>A list of meetings that are not planned.</returns>
        public IEnumerable<Meeting> GetAllOpenAndClosedMeetings()
        {
            return Meetings
                .Where(meeting => meeting.Status != MeetingStatus.Planned)
                .OrderByDescending(m => m.End);
        }

        /// <summary>
        /// Returns all the open and closed meetings for this group where the Meeting start date is on or after
        /// 16 October 2011 (new Meetings).
        /// </summary>
        /// <returns>A list of new meetings that are not planned.</returns>
        public IEnumerable<Meeting> GetAllNewOpenAndClosedMeetings()
        {
            return GetAllOpenAndClosedMeetings()
                .Where(meeting => meeting.Start >= _meetingDateTimeCutoff);
        }

        /// <summary>
        /// Gets the name of the Group.
        /// </summary>
        /// <returns>The group's name.</returns>
        public override string ToString()
        {
            return Name;
        }

        /// <summary>
        /// Gets the group's name to display in documents.
        /// </summary>
        /// <returns><see cref="FullName"/> property if it exists, otherwise uses <see cref="Name"/>.
        /// </returns>
        public string GetGroupDocumentName()
        {
            var displayName = FullName;

            if (string.IsNullOrWhiteSpace(displayName))
            {
                displayName = Name;
            }

            return displayName;
        }

        /// <summary>
        /// Ensures that the hierarchy of containers is not recursive.
        /// </summary>
        /// <param name="seenGroups">The <see cref="Group"/>s already seen.</param>
        /// <exception cref="CyclicHeirarchyException">Thrown when the group encounters itself in the seen groups list.</exception>
        protected void RecursiveParentageCheck(ICollection<Group> seenGroups)
        {
            // Should not have already seen this group.
            if (seenGroups.Contains(this))
            {
                throw new CyclicHeirarchyException("Change in group hierarchy would result in a recursive hierarchy");
            }

            // Reached the root on null?
            if (Parent == null)
            {
                return;
            }

            // Add this group to seen groups and continue hierarchy traversal
            seenGroups.Add(this);
            Parent.RecursiveParentageCheck(seenGroups);
        }

        /// <summary>
        /// Gets the current meeting for the group.
        /// </summary>
        /// <returns>The current meeting for the group, or null if there isn't one.</returns>
        private Meeting GetCurrentMeeting()
        {
            return Meetings
                .Where(meeting => meeting.Status == MeetingStatus.Open)
                .OrderBy(meeting => meeting.End)
                .FirstOrDefault();
        }
    }
}
