using System;
using Nato.Cms.Domain.Models.DistributionLists;

namespace Nato.Cms.App.Web.Models.DistributionLists
{
    /// <summary>
    /// View model used when archiving a <see cref="DistributionList"/>.
    /// </summary>
    public class ArchiveDistributionListViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ArchiveDistributionListViewModel"/> class.
        /// </summary>
        /// <param name="listToArchive">The list that is being archived.</param>
        public ArchiveDistributionListViewModel(DistributionList listToArchive)
        {
            if (listToArchive == null)
            {
                throw new ArgumentNullException(nameof(listToArchive));
            }

            Id = listToArchive.Id;
            Name = listToArchive.Name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ArchiveDistributionListViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC model binding.</remarks>
        public ArchiveDistributionListViewModel()
        {
        }

        /// <summary>
        /// Gets the ID of the list to archive.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets the name of the list to archive.
        /// </summary>
        public string Name { get; private set; }
    }
}