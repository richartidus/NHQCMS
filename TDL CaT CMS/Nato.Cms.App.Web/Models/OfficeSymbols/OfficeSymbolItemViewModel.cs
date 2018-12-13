using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.OfficeSymbols
{
    /// <summary>
    /// View model for <see cref="OfficeSymbol"/>.
    /// </summary>
    public class OfficeSymbolItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OfficeSymbolItemViewModel"/> class.
        /// </summary>
        /// <param name="officeSymbol">Symbol view model is for.</param>
        public OfficeSymbolItemViewModel(OfficeSymbol officeSymbol)
        {
            Id = officeSymbol.Id;
            Name = officeSymbol.Name;
            NatoOrganisations = PopulateNatoOrganisations(officeSymbol);
        }

        /// <summary>
        /// Gets the database ID of the symbol.
        /// </summary>
        public int Id { get; }

        /// <summary>
        /// Gets the name of the symbol.
        /// </summary>
        public string Name { get; }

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