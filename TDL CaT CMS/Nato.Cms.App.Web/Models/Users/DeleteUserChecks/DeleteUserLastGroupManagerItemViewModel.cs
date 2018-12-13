using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for viewing a single group that the <see cref="User"/> being deletedd is last group manager.
    /// </summary>
    public class DeleteUserLastGroupManagerItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserLastGroupManagerItemViewModel"/> class.
        /// </summary>
        /// <param name="group">The group to initialize the view model with.</param>
        public DeleteUserLastGroupManagerItemViewModel(Group group)
        {
            if (group == null)
            {
                throw new ArgumentNullException(nameof(group), "Cannot be null");
            }

            GroupId = group.Id;
            GroupName = group.Name;
            LastGroupManagerFullName = group.Accounts.Where(a => a.Role == Domain.Models.Enums.AccountRole.GroupManager)
                .Select(a => a.User.DisplayName).FirstOrDefault();
            UserId = group.Accounts.Where(a => a.Role == Domain.Models.Enums.AccountRole.GroupManager)
                .Select(a => a.User.Id).FirstOrDefault();
        }

        /// <summary>
        /// Gets the GroupId of the group.
        /// </summary>
        [Required]
        public int? GroupId { get; private set; }

        /// <summary>
        /// Gets the Name of the group.
        /// </summary>
        public string GroupName { get; private set; }

        /// <summary>
        /// Gets the full name of last group manager user.
        /// </summary>
        public string LastGroupManagerFullName { get; private set; }

        /// <summary>
        /// Gets the userId of user being deleted.
        /// </summary>
        [Required]
        public int? UserId { get; private set; }

    }
}