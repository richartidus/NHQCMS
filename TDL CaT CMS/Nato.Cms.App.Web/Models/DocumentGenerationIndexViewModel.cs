using System.Collections.Generic;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model representing the creation of a new <see cref="Document"/>.
    /// </summary>
    public class DocumentGenerationIndexViewModel
    {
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
