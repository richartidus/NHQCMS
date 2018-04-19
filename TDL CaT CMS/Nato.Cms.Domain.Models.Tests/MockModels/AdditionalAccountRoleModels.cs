using System.Collections.Generic;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mocked <see cref="AdditionalAccountRole"/> models for use in tests.
    /// </summary>
    public class AdditionalAccountRoleModels
    {
        /// <summary>
        /// Retrieve a valid <see cref="AdditionalAccountRole"/> for use in tests.
        /// </summary>
        /// <param name="name">The name of the <see cref="AdditionalAccountRole"/>.</param>
        /// <param name="role">The <see cref="AdditionalRole"/> that the <see cref="AdditionalAccountRole"/> will be comprised of.</param>
        /// <param name="id">The Id of the <see cref="AdditionalAccountRole"/>.</param>
        /// <returns>A valid <see cref="AdditionalAccountRole"/> entity.</returns>
        public static AdditionalAccountRole GetValidAdditionalAccountRole(string name, AdditionalRole role, int id = 0)
        {
            return new AdditionalAccountRole(name, id)
            {
                Role = role
            };
        }

        /// <summary>
        /// Retrieve a valid list of <see cref="AdditionalAccountRole"/>, which mocks the actual setup in the system.
        /// </summary>
        /// <returns>A valid list of <see cref="AdditionalAccountRole"/> for use in tests.</returns>
        public static IEnumerable<AdditionalAccountRole> GetValidAdditionalRoleSet()
        {
            var additionalAccountRoles = new List<AdditionalAccountRole>()
            {
                new AdditionalAccountRole("Chairperson", 1) { Abbreviation = "CHP", Role = AdditionalRole.Chairperson },
                new AdditionalAccountRole("Co-Chairperson", 2) { Abbreviation = "CCHP", Role = AdditionalRole.CoChairperson },
                new AdditionalAccountRole("Vice-Chairperson", 3) { Abbreviation = "VCP", Role = AdditionalRole.ViceChairperson },
                new AdditionalAccountRole("Co-Vice-Chairperson", 4) { Abbreviation = "CVCP", Role = AdditionalRole.CoViceChairperson },
                new AdditionalAccountRole("Secretary", 5) { Abbreviation = "SEC", Role = AdditionalRole.Secretary }
            };

            return additionalAccountRoles;
        }
    }
}
