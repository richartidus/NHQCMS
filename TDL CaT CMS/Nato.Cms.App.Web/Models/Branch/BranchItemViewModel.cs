using System;
using System.ComponentModel;
using BranchEntity = Nato.Cms.Domain.Models.Branch;

namespace Nato.Cms.App.Web.Models.Branch
{
    /// <summary>
    /// View model for a <see cref="BranchEntity"/>
    /// </summary>
    public class BranchItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BranchItemViewModel"/> class.
        /// </summary>
        /// <param name="branch">The <see cref="BranchEntity"/> to build the view model with.</param>
        public BranchItemViewModel(BranchEntity branch)
        {
            if (branch == null)
            {
                throw new ArgumentNullException(nameof(branch), "Cannot be null.");
            }

            Id = branch.Id;
            Name = branch.Name;
            if (branch.BranchHead == null)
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
        /// Gets or sets the Id of the <see cref="BranchEntity"/>.
        /// </summary>
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the Name of the <see cref="BranchEntity"/>.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the branch head.
        /// </summary>
        [DisplayName("Head of Branch")]
        public string BranchHead { get; set; }
    }
}