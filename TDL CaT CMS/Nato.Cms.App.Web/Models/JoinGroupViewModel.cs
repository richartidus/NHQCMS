using System.Collections.Generic;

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
        /// <param name="isNhq3csUser">Boolean value indicating whether the current user is an NHQC3s user.</param>
        public JoinGroupViewModel(IEnumerable<JoinGroupListViewModel> groupViewModels, bool isNhq3csUser = false)
        {
            Groups = groupViewModels;
            IsNhq3csUser = isNhq3csUser;
        }

        /// <summary>
        /// Gets or sets the view models for the groups that are available.
        /// </summary>
        public IEnumerable<JoinGroupListViewModel> Groups { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is an NHQC3S user.
        /// </summary>
        public bool IsNhq3csUser { get; set; }
    }
}