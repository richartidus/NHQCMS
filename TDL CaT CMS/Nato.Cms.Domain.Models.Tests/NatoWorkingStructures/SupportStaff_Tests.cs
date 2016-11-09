using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Tests for the SupportStaff model.
    /// </summary>
    [TestClass]
    public class SupportStaff_Tests : DocumentOwner_TestsBase<SupportStaff>
    {
        /// <summary>
        /// Support staff constructor
        /// </summary>
        public SupportStaff_Tests()
            : base(
                new DocumentOwnerSpecification<SupportStaff>()
                {
                    ExampleFactoryMethod = () => new SupportStaff("CaP/2 Nav/Ident Support Staff", "CP2"),
                    ValidNameExamples =
                        new[]
                        {
                            "C3S Support Staff",
                            "MC3 Support Staff",
                            "NPMA-NPAG Support Staff",
                            "CaP/1 CIS Support Staff",
                            "CaP/4 IA & Cyber Defense Support Staff"
                        },
                    InvalidNameExamples =
                        new[]
                        {
                            "!C3S Support Staff",
                            string.Empty,
                            " ",
                            "LOS<Comms>CaT<Support>Staff",
                            "CaP/2 Nav/Ident Support Staff)"
                        },
                    ValidAbbreviationExamples = new[] { "C3S", "MCS", "TWS", "C4S" },
                    InvalidAbbreviationExamples =
                        new[] { "C3SC3S", "MCSMCSMCS", "TWSTWSTWSTWS", "C4SC4SC", "!C3S", "a@", "e?", "DL." },
                })
        {
        }

        /// <summary>
        /// Ensure that SupportStaff is constructed with name.
        /// </summary>
        [TestMethod]
        public void SupportStaffConstructorTest()
        {
            var expectedName = "C3S Support Staff";

            var supportStaff = new SupportStaff(expectedName, "C3S");

            Assert.AreEqual(expectedName, supportStaff.Name);
        }
    }
}
