using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Models.Editors.SearchTypeAheadEditor;
using BranchEntity = Nato.Cms.Domain.Models.Branch;

namespace Nato.Cms.App.Web.Models.Branch
{
    /// <summary>
    /// View model for updating a <see cref="BranchEntity"/>.
    /// </summary>
    public class UpdateBranchViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateBranchViewModel"/> class.
        /// </summary>
        /// <param name="branch">The <see cref="BranchEntity"/> to build the view model with.</param>
        public UpdateBranchViewModel(BranchEntity branch)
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
        /// <remarks>
        /// Parameterless constructor required by EF for model binding.
        /// </remarks>
        public UpdateBranchViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="BranchEntity"/>.
        /// </summary>
        [Required]
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the Name of the <see cref="BranchEntity"/> to update.
        /// </summary>
        [Required]
        [MaxLength(20)]
        [DisplayName("Branch Name")]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the name of the branch head.
        /// </summary>
        public string HeadOfBranchName { get; set; }

        /// <summary>
        /// Gets or sets the search typeahead for the head of branch.
        /// </summary>
        [Required]
        [DisplayName("Head of Branch")]
        public SearchTypeAheadEditorModel HeadOfBranch { get; set; } = new SearchTypeAheadEditorModel();
    }
}