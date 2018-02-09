using Nato.Cms.App.Web.Models.Editors.ReleasabilityMembersEditor;

namespace Nato.Cms.App.Web.Models.Releasabilities
{
    /// <summary>
    /// View modal used when a ReleasabilityMembersViewModel editor is displayed in a modal.
    /// </summary>
    public class ReleasabilityMembersViewModelModal
    {
        /// <summary>
        /// The member communities/nations for the releasability view model.
        /// </summary>
        public ReleasabilityMembersViewModel Members { get; set; }
            = new ReleasabilityMembersViewModel();
    }
}
