using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.NhqReports
{
    /// <summary>
    /// View model displaying details of a <see cref="User"/>.
    /// </summary>
    public class GroupUserInfoViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GroupUserInfoViewModel"/> class.
        /// </summary>
        /// <param name="group">The <see cref="Group"/> to initialise with.</param>
        /// <param name="user">The <see cref="User"/> to initialise with.</param>
        public GroupUserInfoViewModel(Group group, User user)
        {
            GroupName = group.Name;
            UserFullName = user.DisplayName;
            UserEmail = user.Email;
            if (user.Sessions.Count(s => s.Archived == false) > 0)
            {
                UserLastLogin = user.Sessions.FirstOrDefault(s => s.Id == user.Sessions
                    .Where(w => w.Archived == false)
                    .Max(m => m.Id))
                    .CreatedDate;
            }
        }

        /// <summary>
        /// Gets or sets the Group name for the user.
        /// </summary>
        [DisplayName("Group")]
        public string GroupName { get; set; }

        /// <summary>
        /// Gets or sets the Group name for the user.
        /// </summary>
        [DisplayName("User Name")]
        public string UserFullName { get; set; }

        /// <summary>
        /// Gets the users email address.
        /// </summary>
        [DataType(DataType.EmailAddress)]
        public string UserEmail { get; private set; }

        /// <summary>
        /// Gets or sets the Group name for the user.
        /// </summary>
        [DisplayName("Last Login")]
        public DateTimeOffset? UserLastLogin { get; set; }
    }
}
