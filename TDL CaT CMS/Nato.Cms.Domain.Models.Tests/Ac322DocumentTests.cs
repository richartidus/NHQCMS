using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Tests for <see cref="Ac322Document"/>.
    /// </summary>
    [TestClass]
    public class Ac322DocumentTests
    {
        /// <summary>
        /// Ensures that <see cref="ImsDocument.FormattedActionOfficers"/> returns the correct format
        /// for a single officer which has <see cref="SubStatuses.Civilian"/>.
        /// </summary>
        [TestMethod]
        public void FormattedActionOfficers_SingleCivilianOfficer_FormatsName()
        {
            var actionOfficer = UserModels.GetValidUser();
            actionOfficer.SubStatus = SubStatuses.Civilian;
            var expectedName = string.Format(
                "{0}. {1}, {2} CIV (ext {3})",
                actionOfficer.FirstName[0],
                actionOfficer.LastName,
                actionOfficer.GetParticipatingEntity().Abbreviation,
                actionOfficer.Phone.Substring(Math.Max(0, actionOfficer.Phone.Length - 4)));

            var ac322Document = DocumentModels.GetValidAc322DocumentModel();
            ac322Document.ActionOfficers = new[] { actionOfficer };

            Assert.AreEqual(expectedName, ac322Document.FormattedActionOfficers());
        }

        /// <summary>
        /// Ensures that <see cref="ImsDocument.FormattedActionOfficers"/> returns the correct format
        /// for a single officer which has <see cref="SubStatuses.Military"/>.
        /// </summary>
        [TestMethod]
        public void FormattedActionOfficers_SingleMilitaryOfficer_FormatsName()
        {
            var actionOfficer = UserModels.GetValidUser();
            actionOfficer.SubStatus = SubStatuses.Military;
            var expectedName = string.Format(
                "{0} {1}. {2}, {3} {4} (ext {5})",
                actionOfficer.NatoRankTitle.Name,
                actionOfficer.FirstName[0],
                actionOfficer.LastName,
                actionOfficer.GetParticipatingEntity().Abbreviation,
                actionOfficer.MilitaryService.Abbreviation,
                actionOfficer.Phone.Substring(Math.Max(0, actionOfficer.Phone.Length - 4)));

            var ac322Document = DocumentModels.GetValidAc322DocumentModel();
            ac322Document.ActionOfficers = new[] { actionOfficer };

            Assert.AreEqual(expectedName, ac322Document.FormattedActionOfficers());
        }
    }
}
