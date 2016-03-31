using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Models.Domain.Exceptions;
using Nato.Cms.Domain.Services.UserService.Exceptions;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a group within the C3 board structure
    /// </summary>
    public abstract class Group : DataStoreEntityBase
    {
        /// <summary>
        /// Collection of Children for this group
        /// </summary>
        private ICollection<Group> m_children = new Collection<Group>();

        /// <summary>
        /// Member variable behind public property <see cref="FullName"/>
        /// </summary>
        private string m_fullName;

        /// <summary>
        /// Member variable for <see cref="Meetings"/>.
        /// </summary>
        private ICollection<Meeting> m_meetings = new Collection<Meeting>();

        /// <summary>
        /// Member variable for the <see cref="Name"/> property
        /// </summary>
        private string m_Name = string.Empty;

        /// <summary>
        /// Member variable for this group
        /// </summary>
        private Group m_Parent = default(Group);

        /// <summary>
        /// Only return Meetings on or after this date.
        /// </summary>
        private readonly DateTime _meetingDateTimeCutoff = new DateTime(2011, 10, 16);

        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected Group()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Group"/> class.
        /// </summary>
        /// <param name="name">Name of the group</param>
        protected Group(string name)
            : this(name, default(int))
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Group"/> class.
        /// </summary>
        /// <param name="name">Name of the group</param>
        /// <param name="id">Id of the object</param>
        protected Group(string name, int id)
            : base(id)
        {
            Name = name;
        }

        /// <summary>
        /// Navigation property to accounts that belong to this group.
        /// </summary>
        public virtual ICollection<Account> Accounts { get; set; }

        /// <summary>
        /// Meetings that are run by the group.
        /// </summary>
        public virtual ICollection<Meeting> Meetings
        {
            get { return m_meetings; }
            set { m_meetings = value; }
        }

        /// <summary>
        /// Name of the group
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

                if (value == string.Empty)
                {
                    throw new ArgumentException("Name cannot be empty", "Name");
                }

                value.Trim();

                m_Name = value;
            }
        }

        /// <summary>
        /// Group that this group is a part of
        /// </summary>
        public virtual Group Parent
        {
            get { return m_Parent; }

            private set { m_Parent = value; }
        }

        /// <summary>
        /// Id of the parent. Used by EF for navigation
        /// </summary>
        public int? ParentId { get; set; }

        /// <summary>
        /// List of groups that this group is a parent to
        /// </summary>
        public virtual ICollection<Group> Children
        {
            get { return m_children; }
        }

        /// <summary>
        /// ID of the groups support staff. Used by EF for navigation.
        /// </summary>
        public int SupportStaffId { get; set; }

        /// <summary>
        /// The support staff for the group.
        /// </summary>
        public virtual SupportStaff SupportStaff { get; set; }

        /// <summary>
        /// The type of this group
        /// </summary>
        public GroupType GroupType { get; set; }

        /// <summary>
        /// Full name of the group.
        /// </summary>
        public string FullName
        {
            get
            {
                return m_fullName;
            }

            set
            {
                if (value != null)
                {
                    value = value.Trim();
                }

                m_fullName = value;
            }
        }

        /// <summary>
        /// Prefix that will be used in the generation of document numbers for the group
        /// </summary>
        public string DocumentPrefix { get; set; }

        /// <summary>
        /// Contains the path to the Groups logo
        /// </summary>
        public string GroupLogoLocation { get; set; }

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
        /// Whether the group has an active current meeting.
        /// </summary>
        public bool HasCurrentMeeting
        {
            get { return GetCurrentMeeting() != null; }
        }

        /// <summary>
        /// Changes the parent of the group
        /// </summary>
        /// <param name="parent">New parent</param>
        public void ChangeParent(Group parent)
        {
            if (Parent != parent)
            {
                if (Equals(parent))
                {
                    throw new ArgumentException("Cannot set parent as self", "parent");
                }
                else if (parent != null)
                {
                    var seenContainers = new List<Group>();
                    seenContainers.Add(this);
                    parent.RecursiveParentageCheck(seenContainers);
                }

                var oldParent = Parent;
                m_Parent = parent;

                if (Parent != null)
                {
                    Parent.AddChild(this);
                }

                if (oldParent != null)
                {
                    oldParent.RemoveChild(this);
                }
            }
        }

        /// <summary>
        /// Ensures that the hierarchy of containers is not recursive
        /// </summary>
        /// <exception cref="CyclicHeirarchException">Thrown when the group encounters itself in the seen groups list</exception>
        public void RecursiveParentageCheck(ICollection<Group> seenGroups)
        {
            // Should not have already seen this group
            if (seenGroups.Contains(this))
            {
                throw new CyclicHeirarchyException("Change in group hierarchy would result in a recursive hierarchy");
            }

            // Reached the root on null
            if (Parent == null)
            {
                return;
            }

            // add this group to seen groups and continue hierarchy traversal
            seenGroups.Add(this);
            Parent.RecursiveParentageCheck(seenGroups);
        }

        /// <summary>
        /// Adds a child group to this group
        /// </summary>
        /// <param name="child">Child to add</param>
        public void AddChild(Group child)
        {
            if (child == null)
            {
                throw new ArgumentNullException("child");
            }

            if (Parent != null)
            {
                var seenContainers = new List<Group>();
                seenContainers.Add(child);
                Parent.RecursiveParentageCheck(seenContainers);
            }

            if (!m_children.Contains(child))
            {
                m_children.Add(child);
            }

            if (child.Parent != this)
            {
                child.ChangeParent(this);
            }
        }

        /// <summary>
        /// Removes a child from the group
        /// </summary>
        /// <param name="child">Child to remove</param>
        public void RemoveChild(Group child)
        {
            if (child == null)
            {
                throw new ArgumentException("Child cannot be null", "child");
            }
            if (!Children.Contains(child))
            {
                throw new ArgumentException("Group does not contain this child", "child");
            }

            if (child.Parent == this)
            {
                child.ChangeParent(null);
            }

            m_children.Remove(child);
        }

        /// <summary>
        /// Gets a users account for the group.
        /// </summary>
        /// <param name="user">The user to get the group account for.</param>
        /// <returns>The users account for the group.</returns>
        /// <exception cref="GroupAccountNotFoundException">Thrown if the user does not have an account for the group.</exception>
        public Account GetAccountForUser(User user)
        {
            var userAccount = Accounts.FirstOrDefault(account => account.User.Id == user.Id);

            if (userAccount == null)
            {
                throw new GroupAccountNotFoundException(
                    string.Format(
                        "Account for User ID: {0} | Group ID: {1} could not be found.",
                        user.Id,
                        Id));
            }

            return userAccount;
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
        /// Checks to see if the group has an activated account for the provided user.
        /// </summary>
        /// <param name="user">The user to check for an account.</param>
        /// <returns>True if the user is in the group with an active account, false otherwise.</returns>
        public bool IsActiveInGroup(User user)
        {
            var accountExists = Accounts.Any(
                account => account.User.Id == user.Id
                && account.Status == Account.AccountStatus.Activated);

            return accountExists;
        }

        /// <summary>
        /// Whether the group is currently accepting new submissions
        /// </summary>
        /// <returns>Boolean value indicating whether or not the group may accept new document submissions.</returns>
        public abstract bool AcceptingNewSubmissions();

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
    }
}
