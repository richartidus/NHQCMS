using System.Collections.Generic;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Sample <see cref="OfficeSymbol"/> models for use in tests.
    /// </summary>
    public static class OfficeSymbolModels
    {
        /// <summary>
        /// Gets an <see cref="OfficeSymbol"/> which is considered to be valid in tests.
        /// </summary>
        /// <param name="id">ID for the sample object.</param>
        /// <returns>Object that is considered valid in tests.</returns>
        public static OfficeSymbol GetValidOfficeSymbol(int id = 1)
        {
            return new OfficeSymbol("ISB", id)
            {
                NatoAgencies = new List<NatoAgency> { NatoAgencyModels.GetValidNatoAgency() }
            };
        }
    }
}
