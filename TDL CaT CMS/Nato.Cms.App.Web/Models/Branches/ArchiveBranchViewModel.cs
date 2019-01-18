using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Branches
{
    /// <summary>
    /// View model for archiving a <see cref="Branch"/>.
    /// </summary>
    public class ArchiveBranchViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ArchiveBranchViewModel"/> class.
        /// </summary>
        /// <param name="id">The Id of the <see cref="Branch"/> to archive.</param>
        public ArchiveBranchViewModel(int id)
        {
            Id = id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ArchiveBranchViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Parameterless constructor required by EF for model binding.
        /// </remarks>
        public ArchiveBranchViewModel()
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
        public string Name { get; set; }
    }
}