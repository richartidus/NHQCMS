using System;
using Nato.Cms.Domain.Models.DistributionLists;

namespace Nato.Cms.App.Web.Models.DistributionLists
{
    /// <summary>
    /// View model for <see cref="DistributionList"/>.
    /// </summary>
    public class DistributionListItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DistributionListItemViewModel"/> class.
        /// </summary>
        /// <param name="distributionList">List view model is for.</param>
        public DistributionListItemViewModel(DistributionList distributionList)
        {
            if (distributionList == null)
            {
                throw new ArgumentNullException(nameof(distributionList));
            }

            Id = distributionList.Id;
            Name = distributionList.Name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DistributionListItemViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public DistributionListItemViewModel()
        {
        }

        /// <summary>
        /// Gets the database ID of the list.
        /// </summary>
        public int Id { get; }

        /// <summary>
        /// Gets the name of the list.
        /// </summary>
        public string Name { get; }
    }
}