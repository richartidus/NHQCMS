using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Builders;
using Nato.Cms.App.Web.Builders.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Builders
{
    /// <summary>
    /// Tests for the <see cref="MilitaryServiceViewModelBuilder"/> class.
    /// </summary>
    [TestClass]
    public class MilitaryServiceViewModelBuilderTests
    {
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
            var service = MilitaryServiceModel.GetValidMilitaryService(1);

            builder.SetDomainModel(service);

            Assert.AreEqual(service.Id, builder.Build().Id);
        }

        /// <summary>
        /// Test that providing a military service and calling <see cref="MilitaryServiceViewModelBuilder.Build"/>
        /// Associates the correct name property.
        /// </summary>
        [TestMethod]
        public void Build_GivenMilitaryService_AssociatedName()
        {
            var builder = new MilitaryServiceViewModelBuilder();
            var service = MilitaryServiceModel.GetValidMilitaryService(1);

            builder.SetDomainModel(service);

            Assert.AreEqual(service.Name, builder.Build().Name);
        }

        /// <summary>
        /// Test that providing a military service and calling <see cref="MilitaryServiceViewModelBuilder.Build"/>
        /// Associates the correct abbreviation value.
        /// </summary>
        [TestMethod]
        public void Build_GivenMilitaryService_AssociatesAbbreviation()
        {
            var builder = new MilitaryServiceViewModelBuilder();
            var service = MilitaryServiceModel.GetValidMilitaryService(1);

            builder.SetDomainModel(service);

            Assert.AreEqual(service.Abbreviation, builder.Build().Abbreviation);
        }

        /// <summary>
        /// Test that providing a military service and calling <see cref="MilitaryServiceViewModelBuilder.Build"/>
        /// Associates the correct archived value.
        /// </summary>
        [TestMethod]
        public void Build_GivenMilitaryService_AssociatesArchived()
        {
            var builder = new MilitaryServiceViewModelBuilder();
            var service = MilitaryServiceModel.GetValidMilitaryService(1);

            builder.SetDomainModel(service);

            Assert.AreEqual(service.Archived, builder.Build().Archived);
        }
    }
}
