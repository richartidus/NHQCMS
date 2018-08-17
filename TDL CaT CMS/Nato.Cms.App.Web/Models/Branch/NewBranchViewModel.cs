using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models.Branch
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