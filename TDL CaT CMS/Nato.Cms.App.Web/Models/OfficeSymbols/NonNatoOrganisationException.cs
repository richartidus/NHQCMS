using System;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.OfficeSymbols
{
    /// <summary>
    /// Exception thrown when an Other NATO / Non-NATO Organisation structure is provided to an object
    /// that requires a NATO organisation.
    /// </summary>
    [Serializable]
    public class NonNatoOrganisationException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NonNatoOrganisationException"/> class.
        /// </summary>
        /// <param name="nonNatoOrganisation">Structure that is not a NATO organisation.</param>
        public NonNatoOrganisationException(NatoWorkingStructure nonNatoOrganisation)
            : base($"{nonNatoOrganisation.Name} (ID: {nonNatoOrganisation.Id}) is not a NATO organisation " +
                   $"({nameof(NatoBody)} or {nameof(NatoAgency)}).")
        {
            NonNatoOrganisation = nonNatoOrganisation;
        }

        /// <summary>
        /// Gets the <see cref="NatoWorkingStructure"/> that caused the exception.
        /// </summary>
        public NatoWorkingStructure NonNatoOrganisation { get; private set; }
    }
}