using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// The view model containing information regarding adding a new group for a user.
    /// </summary>
    public class JoinGroupViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="JoinGroupViewModel"/> class.
        /// </summary>
        /// <param name="groupViewModels">The view models for the groups that are available.</param>
        /// <param name="isNhqc3sUser">Boolean value indicating whether the current user is an NHQC3S user.</param>
        public JoinGroupViewModel(IEnumerable<JoinGroupListViewModel> groupViewModels, bool isNhqc3sUser = false)
        {
            Groups = groupViewModels;
            IsNhqc3SUser = isNhqc3sUser;
        }

        /// <summary>
        /// Gets or sets the view models for the groups that are available.
        /// </summary>
        public IEnumerable<JoinGroupListViewModel> Groups { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is an NHQC3S user.
        /// </summary>
        public bool IsNhqc3SUser { get; set; }

        /// <summary>
        /// Gets or sets the status of the <see cref="User"/>.
        /// </summary>
        public Statuses UserStatus { get; set; }
    }
}