using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Tests for the <see cref="MilitaryService"/> class.
    /// </summary>
    public static class MilitaryServiceModel
    {
        /// <summary>
        /// Return a new <see cref="MilitaryService"/> for test cases.
        /// </summary>
        /// <returns>Test <see cref="MilitaryService"/> for test cases.</returns>
        public static MilitaryService GetValidMilitaryService(int militaryServiceId)
        {
            return new MilitaryService(militaryServiceId)
            {
                Abbreviation = "AT",
                Name = "A Test Service",
                Archived = false
            };
        }
    }
}
