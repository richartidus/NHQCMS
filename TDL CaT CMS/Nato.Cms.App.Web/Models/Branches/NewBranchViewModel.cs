using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Models.Editors.SearchTypeAheadEditor;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Branches
{
    /// <summary>
    /// View model for creating a new <see cref="Branch"/>.
    /// </summary>
    public class NewBranchViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NewBranchViewModel"/> class.
        /// </summary>
        public NewBranchViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the name of the <see cref="Branch"/>.
        /// </summary>
        [Required]
        [MaxLength(20)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the search typeahead for the <see cref="Branch.BranchHead"/>.
        /// </summary>
        [Required]
        [DisplayName("Head of Branch")]
        public SearchTypeAheadEditorModel HeadOfBranch { get; set; } = new SearchTypeAheadEditorModel();
    }
}