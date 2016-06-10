using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Tests for core <see cref="ImsDocument"/> logic.
    /// </summary>
    [TestClass]
    public class ImsDocumentTests
    {
        /// <summary>
        /// Ensures that <see cref="ImsDocument.FormattedActionOfficers"/> returns the correct format
        /// for a single officer.
        /// </summary>
        [TestMethod]
        public void FormattedActionOfficers_SingleOfficer_FormatsName()
        {
            var actionOfficer = UserModels.GetValidUser();
            var expectedName = string.Format(
                "{0} {1}, {2} ({3})",
                actionOfficer.NatoRankTitle.Name,
                actionOfficer.LastName,
                actionOfficer.OfficeSymbol.Name,
                actionOfficer.Phone.Substring(Math.Max(0, actionOfficer.Phone.Length - 4)));

            var imsDocument = DocumentModels.GetValidImsmDocument();
            imsDocument.ActionOfficers = new[] { actionOfficer };

            Assert.AreEqual(expectedName, imsDocument.FormattedActionOfficers());
        }

        /// <summary>
        /// Ensures that <see cref="ImsDocument.FormattedActionOfficers"/> returns the correct format
        /// for multiple officers.
        /// </summary>
        [TestMethod]
        public void FormattedActionOfficers_MultipleOfficers_FormatsNames()
        {
            var actionOfficerA = UserModels.GetValidUser();
            var actionOfficerB = UserModels.GetValidUser();
            actionOfficerB.FirstName = "Different";
            actionOfficerB.LastName = "Name";

            var expectedString = string.Format(
                "{0} {1}, {2} ({3})\r\n{4} {5}, {6} ({7})",
                actionOfficerA.NatoRankTitle.Name,
                actionOfficerA.LastName,
                actionOfficerA.OfficeSymbol.Name,
                actionOfficerA.Phone.Substring(Math.Max(0, actionOfficerA.Phone.Length - 4)),
                actionOfficerB.NatoRankTitle.Name,
                actionOfficerB.LastName,
                actionOfficerB.OfficeSymbol.Name,
                actionOfficerB.Phone.Substring(Math.Max(0, actionOfficerB.Phone.Length - 4)));

            var imsDocument = DocumentModels.GetValidImsmDocument();
            imsDocument.ActionOfficers = new[] { actionOfficerA, actionOfficerB };

            Assert.AreEqual(expectedString, imsDocument.FormattedActionOfficers());
        }
    }
}
