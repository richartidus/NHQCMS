using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.ConfigurationItems
{
    /// <summary>
    /// View model for archiving a <see cref="ConfigurationItem"/>.
    /// </summary>
    public class ConfigurationItemNewBaselineViewModel : ConfigurationItemViewModel
    {
        /// <summary>
        /// Gets or sets the ID of the <see cref="Group"/> the item is associated with.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the edition name of the proposed edition.
        /// </summary>
        [DisplayName("Proposed Edition Name")]
        [Required]
        public string ProposedEditionName { get; set; }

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