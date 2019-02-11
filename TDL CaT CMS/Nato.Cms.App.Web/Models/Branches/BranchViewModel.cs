using System;
using System.ComponentModel;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Branches
{
    /// <summary>
    /// View model for a <see cref="Branch"/>
    /// </summary>
    public class BranchViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BranchViewModel"/> class.
        /// </summary>
        /// <param name="branch">The <see cref="Branch"/> to build the view model with.</param>
        public BranchViewModel(Branch branch)
        {
            Branches = branches
                ?? throw new ArgumentNullException(nameof(branches), "Cannot be null.");
        }

            Id = branch.Id;
            Name = branch.Name;
            BranchHead = branch.BranchHead;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BranchViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Parameterless constructor required by EF for model binding.
        /// </remarks>
        public BranchViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Branch"/>.
        /// </summary>
        public IEnumerable<BranchItemViewModel> Branches { get; private set; }

        /// <summary>
        /// Gets the name of the <see cref="Branch.BranchHead"/>.
        /// </summary>
        public string HeadOfBranchDisplayName
        {
            get
            {
                var returnString = string.Empty;
                if (BranchHead == null)
                {
                    returnString = "(To be determined)";
                }
                else
                {
                    returnString = BranchHead.DisplayName;
                }

                return returnString;
            }
        }

        /// <summary>
        /// Gets or sets the <see cref="Branch.Name"/>.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Branch.BranchHead"/>.
        /// </summary>
        [DisplayName("Head of Branch")]
        public User BranchHead { get; set; }
    }
}