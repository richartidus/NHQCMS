using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.Editors.ReleasabilityMembersEditor
{
    /// <summary>
    /// View model used to represent the members (communities/nations) of a releasability.
    /// </summary>
    public class ReleasabilityMembersViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityMembersViewModel"/> class.
        /// </summary>
        public ReleasabilityMembersViewModel()
        {
            CommunitiesList = new List<CheckableListTableViewModel>();
            NationsList = new List<LinkedCheckableListTableViewModel>();
        }

        /// <summary>
        /// Gets or sets the list of communities.
        /// </summary>
        /// <remarks>
        /// <see cref="List{T}"/> instead of <see cref="IEnumerable{T}"/> so contents of list
        /// can be edited (e.g. marking checked / forced items).
        /// </remarks>
        public List<CheckableListTableViewModel> CommunitiesList { get; set; }

        /// <summary>
        /// Gets or sets the list of nations.
        /// </summary>
        /// <remarks>
        /// <see cref="List{T}"/> instead of <see cref="IEnumerable{T}"/> so contents of list
        /// can be edited (e.g. marking checked / forced items).
        /// </remarks>
        public List<LinkedCheckableListTableViewModel> NationsList { get; set; }
    }
}
