using System;
using System.ComponentModel;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Branches
{
    /// <summary>
    /// View model for a <see cref="Branch"/>
    /// </summary>
    public class BranchItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BranchItemViewModel"/> class.
        /// </summary>
        /// <param name="branch">The <see cref="Branch"/> to build the view model with.</param>
        public BranchItemViewModel(Branch branch)
        {
            if (branch == null)
            {
                throw new ArgumentNullException(nameof(branch), "Cannot be null.");
            }

            Id = branch.Id;
            Name = branch.Name;
            if (branch.BranchHead != null)
            {
               BranchHead = branch.BranchHead.DisplayName;
            }
            else
            {
                BranchHead = "(To be determined)";
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BranchItemViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Parameterless constructor required by EF for model binding.
        /// </remarks>
        public BranchItemViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Branch"/>.
        /// </summary>
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the Name of the <see cref="Branch"/>.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the branch head.
        /// </summary>
        [DisplayName("Head of Branch")]
        public string BranchHead { get; set; }
    }
}