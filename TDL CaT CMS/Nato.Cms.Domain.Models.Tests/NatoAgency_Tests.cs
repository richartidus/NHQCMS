using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Tests for the NATO agency class
    /// </summary>
    [TestClass]
    public class NatoAgency_Tests : NatoWorkingStructureEntity_TestsBase<NatoAgency>
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public NatoAgency_Tests()
            : base
                (
                new NatoWorkingStructureSpecification<NatoAgency>()
                {
                    NatoWorkingStructureExampleFactoryMethod = () => new NatoAgency("NATO HQ", NatoBodyModels.GetValidNatoBody()),
                    ValidNameExamples = new[]
                    {
                        "NATO HQ",
                        "International Staff",
                        "International Military Staff",
                        "NHQC3 Staff",
                        "HQ JFC Brunssum",
                        "HQ JFC Naples",
                        "HQ Allied Air Command",
                        "HQ Allied Land Command",
                        "HQ Allied Maritime Command",
                        "NATO Military Liasion Office Belgrade",
                        "NATO HQ Sarajevo",
                        "NATO HQ Skopje",
                        "HQ ARRC",
                        "HQ Euro Corps",
                        "MN Corps Northeast",
                        "HQ RD ITA Corps",
                        "HQ RD TUR Corps",
                        "HQ RD DEU Corps",
                        "HQ RD ESP Corps",
                        "HQ RD FRA Corps",
                        "HQ RD GRC Corps",
                        "NAEW&C FC",
                        "E-3A Component",
                        "STRIKFORNATO",
                        "HQ SACT",
                        "Joint Warfare Centre",
                        "NATO Joint Force Training Centre",
                        "NATO Maritime Interdiction Operational Training Center",
                        "NATO School Oberammergau",
                        "Joint Analysis and Lessons learned Centre",
                        "NATO Support Agency",
                        "NATO Standardisation Office",
                        "NATO Communications and Information Agency",
                    },
                    InvalidNameExamples = new[]
                    {
                        "NATO %HQ",
                        "Intern!ation Military Staff",
                    }
                })
        {
        }
    }
}
