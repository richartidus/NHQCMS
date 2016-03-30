using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.OfficeSymbols
{
    /// <summary>
    /// View model for archiving a <see cref="OfficeSymbol"/>.
    /// </summary>
    public class ArchiveOfficeSymbolViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ArchiveOfficeSymbolViewModel"/> class.
        /// </summary>
        /// <param name="officeSymbol">Domain model being archived.</param>
        public ArchiveOfficeSymbolViewModel(OfficeSymbol officeSymbol)
        {
            Id = officeSymbol.Id;
            Name = officeSymbol.Name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ArchiveOfficeSymbolViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Parameterless constructor for MVC model binding.
        /// </remarks>
        public ArchiveOfficeSymbolViewModel()
        {
        }

        /// <summary>
        /// Gets or sets database ID of the symbol to archive.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets name of the symbol to archive.
        /// </summary>
        /// <remarks>
        /// Setter is private to prevent client-side data from being bound
        /// (this should only be set server-side via constructor).
        /// </remarks>
        public string Name { get; private set; }
    }
}
