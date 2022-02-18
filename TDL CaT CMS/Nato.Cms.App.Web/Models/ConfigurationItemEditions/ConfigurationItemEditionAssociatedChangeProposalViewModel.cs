using System.Collections.Generic;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.ConfigurationItemEditions
{
    /// <summary>
    /// View model for archiving a <see cref="ConfigurationItem"/>.
    /// </summary>
    public class ConfigurationItemEditionAssociatedChangeProposalViewModel : ConfigurationItemEditionViewModel
    {
        /// <summary>
        /// Gets or sets the list of <see cref="ChangeProposal"/>s.
        /// </summary>
        /// <remarks>
        /// <see cref="List{T}"/> instead of <see cref="IEnumerable{T}"/> so contents of list
        /// can be edited (e.g. marking checked / forced items).
        /// </remarks>
        public List<CheckableListTableChangeProposalExtensionViewModel> ChangeProposalsList { get; set; }
    }
}