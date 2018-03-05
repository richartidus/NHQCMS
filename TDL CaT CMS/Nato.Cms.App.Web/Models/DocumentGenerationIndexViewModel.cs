using System.Collections.Generic;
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
        public DocumentGenerationIndexViewModel(IEnumerable<Group> availableGroups)
        {
            AvailableGroups = availableGroups;
        }

        /// <summary>
        /// Gets or sets the available <see cref="Group"/>s for the user.
        /// </summary>
        public IEnumerable<Group> AvailableGroups { get; set; }
    }
}
