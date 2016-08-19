using Microsoft.VisualStudio.TestTools.UnitTesting;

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
                    NatoWorkingStructureExampleFactoryMethod = () => new NatoBody("Allied Command Operations"),
                    ValidNameExamples = new[] { "Allied Command Transformation", "Allied Command Operations" },
                    InvalidNameExamples = new[] { "Allied Command Tr!nsformation", " " },
                    ValidAbbreviationExamples = new[] { "ACO", "ACT" },
                    InvalidAbbreviationExamples = new[] { "ACOO", "AC", "A", "AC!", "A1T" },
                })
        {
        }
    }
}
