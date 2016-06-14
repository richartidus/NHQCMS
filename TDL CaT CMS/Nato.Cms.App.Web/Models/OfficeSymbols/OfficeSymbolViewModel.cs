using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.OfficeSymbols
{
    /// <summary>
    /// View model for <see cref="OfficeSymbol"/>.
    /// </summary>
    public class OfficeSymbolViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OfficeSymbolViewModel"/> class.
        /// </summary>
        /// <param name="officeSymbol">Symbol view model is for.</param>
        public OfficeSymbolViewModel(OfficeSymbol officeSymbol)
        {
            Id = officeSymbol.Id;
            Name = officeSymbol.Name;
            NatoAgencies = officeSymbol
                .NatoAgencies
                .Select(agency => agency.Name)
                .OrderBy(agency => agency);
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
        public IEnumerable<string> NatoAgencies { get; }
    }
}