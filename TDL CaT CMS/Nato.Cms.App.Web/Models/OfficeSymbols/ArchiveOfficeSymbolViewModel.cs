using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Nato.Cms.Domain.Models;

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
            NatoOrganisations = PopulateNatoOrganisations(officeSymbol);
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

        /// <summary>
        /// Gets the <see cref="OfficeSymbol.NatoAgencies"/> associated with the symbol.
        /// </summary>
        [DisplayName("Associated NATO Organisations")]
        public IEnumerable<string> NatoOrganisations { get; }

        /// <summary>
        /// Populates <see cref="NatoOrganisations"/>.
        /// </summary>
        /// <param name="officeSymbol">Symbol to populate from.</param>
        /// <returns>List of names to populate <see cref="NatoOrganisations"/> with.</returns>
        private static IEnumerable<string> PopulateNatoOrganisations(OfficeSymbol officeSymbol)
        {
            var natoOrganisations = new List<string>();

            natoOrganisations.AddRange(officeSymbol
                .NatoAgencies
                .Select(agency => agency.Name));
            natoOrganisations.AddRange(officeSymbol
                .NatoBodies
                .Select(agency => agency.Name));
            if (officeSymbol.IncludesNhqc3s)
            {
                natoOrganisations.Add(Domain.Models.Enums.NatoOrganisations.NHQC3S.ToString());
            }

            return natoOrganisations.OrderBy(natoOrganisation => natoOrganisation);
        }
    }
}
