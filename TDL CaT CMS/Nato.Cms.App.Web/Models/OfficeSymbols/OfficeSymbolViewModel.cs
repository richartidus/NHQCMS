using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.OfficeSymbols
{
    public class OfficeSymbolViewModel
    {
        public OfficeSymbolViewModel(OfficeSymbol officeSymbol)
        {
            Id = officeSymbol.Id;
            Name = officeSymbol.Name;
            NatoAgencies = officeSymbol
                .NatoAgencies
                .Select(agency => agency.Name)
                .OrderBy(agency => agency);
        }

        public int Id { get; }

        public string Name { get; }

        [DisplayName("Associated NATO Organisations")]
        public IEnumerable<string> NatoAgencies { get; }
    }
}