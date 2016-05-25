using System.Collections.Generic;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    public class DocumentGenerationIndexViewModel
    {
        public IEnumerable<Group> AvailableGroups { get; set; }

        /// <summary>
        /// View model used by the originators choice releasability selection.
        /// </summary>
        public ReleasabilityMembersViewModel ReleasabilityMembersViewModel { get; set; }
    }
}
