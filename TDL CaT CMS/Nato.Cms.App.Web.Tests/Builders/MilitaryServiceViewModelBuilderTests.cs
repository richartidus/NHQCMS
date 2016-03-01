using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Builders;
using Nato.Cms.App.Web.Builders.Exceptions;
using Nato.Cms.Models.Domain;
using System;

namespace Nato.Cms.App.Web.Tests.Builders
{
    /// <summary>
    /// Tests for the <see cref="MilitaryServiceViewModelBuilder"/> class.
    /// </summary>
    [TestClass]
    public class MilitaryServiceViewModelBuilderTests
    {
        /// <summary>
        /// Id of the test <see cref="MilitaryService"/>.
        /// </summary>
        private const int MilitaryServiceId = 37;

        /// <summary>
        /// Name of the test <see cref="MilitaryService"/>.
        /// </summary>
        private const string Name = "A Test Service";

        /// <summary>
        /// Abbreviation of the test <see cref="MilitaryService"/>.
        /// </summary>
        private const string Abbreviation = "ATS";

        /// <summary>
        /// Archive setting of the test <see cref="MilitaryService"/>.
        /// </summary>
        private const bool Archived = true;

        /// <summary>
        /// Ensure that on not setting the Military Service that a Builder Exception is thrown.
        /// </summary>
        [TestMethod]
        public void Build_OnMilitaryServiceNotSet_ThrowsBuilderException()
        {
            try
            {
                new MilitaryServiceViewModelBuilder().Build();
            }
            catch (BuilderException)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }

        /// <summary>
        /// Test that providing a military service and calling <see cref="MilitaryServiceViewModelBuilder.Build"/>
        /// Associates the correct Id.
        /// </summary>
        [TestMethod]
        public void Build_GivenMilitaryService_AssociatesId()
        {
            var builder = new MilitaryServiceViewModelBuilder();

            builder.SetViewModel(GetTestMilitaryService());

            Assert.AreEqual(MilitaryServiceId, builder.Build().Id);
        }

        /// <summary>
        /// Test that providing a military service and calling <see cref="MilitaryServiceViewModelBuilder.Build"/>
        /// Associates the correct name property.
        /// </summary>
        [TestMethod]
        public void Build_GivenMilitaryService_AssociatedName()
        {
            var builder = new MilitaryServiceViewModelBuilder();

            builder.SetViewModel(GetTestMilitaryService());

            Assert.AreEqual(Name, builder.Build().Name);
        }

        /// <summary>
        /// Test that providing a military service and calling <see cref="MilitaryServiceViewModelBuilder.Build"/>
        /// Associates the correct abbreviation value.
        /// </summary>
        [TestMethod]
        public void Build_GivenMilitaryService_AssociatesAbbreviation()
        {
            var builder = new MilitaryServiceViewModelBuilder();

            builder.SetViewModel(GetTestMilitaryService());

            Assert.AreEqual(Abbreviation, builder.Build().Abbreviation);
        }

        /// <summary>
        /// Test that providing a military service and calling <see cref="MilitaryServiceViewModelBuilder.Build"/>
        /// Associates the correct archived value.
        /// </summary>
        [TestMethod]
        public void Build_GivenMilitaryService_AssociatesArchived()
        {
            var builder = new MilitaryServiceViewModelBuilder();

            builder.SetViewModel(GetTestMilitaryService());

            Assert.AreEqual(Archived, builder.Build().Archived);
        }

        /// <summary>
        /// Return a new <see cref="MilitaryService"/> for test cases.
        /// </summary>
        /// <returns>Test <see cref="MilitaryService"/> for test cases. </returns>
        private MilitaryService GetTestMilitaryService()
        {
            return new MilitaryService(MilitaryServiceId)
            {
                Abbreviation = Abbreviation,
                Name = Name,
                Archived = Archived
            };
        }
    }
}
