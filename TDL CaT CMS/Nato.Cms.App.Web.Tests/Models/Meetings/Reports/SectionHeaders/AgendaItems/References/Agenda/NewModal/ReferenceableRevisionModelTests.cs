using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Agenda.NewModal;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Agenda.NewModal
{
    /// <summary>
    /// Tests for <see cref="ReferenceableRevisionModel"/>.
    /// </summary>
    [TestClass]
    public class ReferenceableRevisionModelTests
    {
        /// <summary>
        /// Ensures the constructor of <see cref="ReferenceableRevisionModel"/> correctly sets properties.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsProperties()
        {
            var expectedRevision = RevisionModels.GetValidRevision();

            var viewModel = new ReferenceableRevisionModel(expectedRevision);

            Assert.AreEqual(expectedRevision.Id, viewModel.Id);
            Assert.AreEqual(expectedRevision.DocumentNumberForRevision, viewModel.DocumentNumberForRevision);
        }

        /// <summary>
        /// Ensures the constructor of <see cref="ReferenceableRevisionModel"/> throws if a null
        /// <see cref="Revision"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullRevision_Throws()
        {
            try
            {
                new ReferenceableRevisionModel(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("revision", exception.ParamName);
            }
        }
    }
}
