using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.Releasabilities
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
        /// List of communities. This is not stored in the actual model.
        /// </summary>
        public List<CheckableListTableViewModel> CommunitiesList { get; set; }

        /// <summary>
        /// List of nations. This is not stored in the actual model.
        /// </summary>
        public List<LinkedCheckableListTableViewModel> NationsList { get; set; }
    }
}
