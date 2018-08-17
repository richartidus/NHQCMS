using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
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
        /// Gets or sets the Id of the head of branch.
        /// </summary>
        [Required]
        [DisplayName("Head of Branch")]
        public int? HeadOfBranchId { get; set; }

        /// <summary>
        /// Gets or sets the list of available heads to be branch head.
        /// </summary>
        public SelectList AvailableHeads { get; set; }
    }
}