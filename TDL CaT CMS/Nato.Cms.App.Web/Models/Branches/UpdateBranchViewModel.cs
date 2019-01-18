using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Models.Editors.SearchTypeAheadEditor;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Branches
{
    /// <summary>
    /// View model for updating a <see cref="Branch"/>.
    /// </summary>
    public class UpdateBranchViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateBranchViewModel"/> class.
        /// </summary>
        /// <param name="branch">The <see cref="Branch"/> to initialize the <see cref="UpdateBranchViewModel"/> with.</param>
        public UpdateBranchViewModel(Branch branch)
        {
            if (branch == null)
            {
                throw new ArgumentNullException(nameof(branch), "Cannot be null.");
            }

            Id = branch.Id;
            Name = branch.Name;
            if (branch.BranchHead != null)
            {
                HeadOfBranch.Id = branch.BranchHead.Id;
                HeadOfBranchName = branch.BranchHead.DisplayName;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateBranchViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor required by EF for model binding.</remarks>
        public UpdateBranchViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Branch"/>.
        /// </summary>
        [Required]
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Branch.Name"/>.
        /// </summary>
        [Required]
        [MaxLength(20)]
        [DisplayName("Branch Name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="Branch.BranchHead"/>.
        /// </summary>
        public string HeadOfBranchName { get; set; }

        /// <summary>
        /// Gets or sets the search typeahead for the <see cref="Branch.BranchHead"/>.
        /// </summary>
        [Required]
        [DisplayName("Head of Branch")]
        public SearchTypeAheadEditorModel HeadOfBranch { get; set; } = new SearchTypeAheadEditorModel();
    }
}