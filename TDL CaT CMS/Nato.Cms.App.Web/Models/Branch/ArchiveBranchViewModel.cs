using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models.Branch
{
    /// <summary>
    /// View model for archiving a branch.
    /// </summary>
    public class ArchiveBranchViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ArchiveBranchViewModel"/> class.
        /// </summary>
        /// <param name="id">The Id of the branch to archive.</param>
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
        /// Gets or sets the Id of the branch.
        /// </summary>
        [Required]
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the branch.
        /// </summary>
        public string Name { get; set; }
    }
}