using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Tests for the NATO body class
    /// </summary>
    [TestClass]
    public class NatoBody_Tests : DocumentOwner_TestsBase<NatoBody>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoBody_Tests"/> class.
        /// </summary>
        public NatoBody_Tests()
            : base(
                new DocumentOwnerSpecification<NatoBody>()
                {
                    ExampleFactoryMethod = () => new NatoBody("Allied Command Operations"),
                    ValidNameExamples = new[] { "Allied Command Transformation", "Allied Command Operations" },
                    InvalidNameExamples = new[] { "Allied Command Tr!nsformation", " " },
                    ValidAbbreviationExamples = new[] { "ACO", "ACT" },
                    InvalidAbbreviationExamples = new[] { "ACOO", "AC", "A", "AC!", "A1T" },
                })
        {
        }

        /// <summary>
        /// Ensures that true is evaluated if the associated <see cref="NatoAgency"/> entities are archived.
        /// </summary>
        [TestMethod]
        public void CanArchive_GivenNatoBody_ReturnsTrueIfAllAgenciesAreArchived()
        {
            var natoBody = new NatoBody("Example Body", 1);
            var agencies = new List<NatoAgency>()
            {
                new NatoAgency("Example A", natoBody, 2) { Archived = true },
                new NatoAgency("Example B", natoBody, 3) { Archived = true },
                new NatoAgency("Example C", natoBody, 4) { Archived = true },
                new NatoAgency("Example D", natoBody, 5) { Archived = true },
                new NatoAgency("Example E", natoBody, 6) { Archived = true },
            };

            natoBody.NatoAgencies = agencies;

            Assert.IsTrue(natoBody.CanArchive());
        }

        /// <summary>
        /// Ensures that false is evaluated if the associated <see cref="NatoAgency"/> entities are not archived.
        /// </summary>
        [TestMethod]
        public void CanArchive_GivenNatoBody_ReturnsFalseIfNatoAgencyNotArchived()
        {
            var natoBody = new NatoBody("Example Body", 1);
            var agencies = new List<NatoAgency>()
            {
                new NatoAgency("Example A", natoBody, 2) { Archived = true },
                new NatoAgency("Example B", natoBody, 3) { Archived = true },
                new NatoAgency("Example C", natoBody, 4) { Archived = false },
                new NatoAgency("Example D", natoBody, 5) { Archived = true },
                new NatoAgency("Example E", natoBody, 6) { Archived = true },
            };

            natoBody.NatoAgencies = agencies;

            Assert.IsFalse(natoBody.CanArchive());
        }
    }
}
