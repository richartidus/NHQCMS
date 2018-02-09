using System.Collections.Generic;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityMembersEditor;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model representing the creation of a new <see cref="Document"/>.
    /// </summary>
    public class DocumentGenerationIndexViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentGenerationIndexViewModel"/> class.
        /// </summary>
        /// <param name="availableGroups">Available <see cref="Group"/> entities within the view model.</param>
        /// <param name="releasabilityViewModel">View model containing the members for <see cref="Releasability"/>s.</param>
        public DocumentGenerationIndexViewModel(IEnumerable<Group> availableGroups, ReleasabilityMembersViewModel releasabilityViewModel)
        {
            AvailableGroups = availableGroups;
            ReleasabilityMembersViewModel = releasabilityViewModel;
        }

        /// <summary>
        /// Gets or sets the available <see cref="Group"/>s for the user.
        /// </summary>
        public IEnumerable<Group> AvailableGroups { get; set; }

        /// <summary>
        /// Gets or sets the view model used by the originators choice releasability selection.
        /// </summary>
        public ReleasabilityMembersViewModel ReleasabilityMembersViewModel { get; set; }
    }
}
