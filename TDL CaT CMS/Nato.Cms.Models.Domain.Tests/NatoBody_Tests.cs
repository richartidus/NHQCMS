using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Data.Migrations;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the NATO body class
    /// </summary>
    [TestClass]
    public class NatoBody_Tests : ParticipatingEntity_TestsBase<NatoBody>
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public NatoBody_Tests()
            : base(
            new ParticipatingEntitySpecifiction<NatoBody>()
            {
                PartcipatingEntityExampleFactoryMethod = () => new NatoBody("Allied Command Operations"),
                ValidNameExamples = new[] { "Allied Command Transformation", "Allied Command Operations" },
                InvalidNameExamples = new[] { "Allied Command Tr!nsformation", "All1ed Command Operations" },
                ValidAbbreviationExamples = new[] { "ACO", "ACT" },
                InvalidAbbreviationExamples = new[] { "ACOO", "AC", "A", "AC!", "A1T" },
            }
            )
        { }
    }
}
