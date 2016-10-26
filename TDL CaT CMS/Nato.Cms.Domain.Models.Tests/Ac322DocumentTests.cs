using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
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

        /// <summary>
        /// Ensures <see cref="Ac322Document.SetCapabilityTeam"/> can be set to a valid value.
        /// </summary>
        [TestMethod]
        public void SetCapabilityTeam_ValidGroup_Stores()
        {
            var ac322Document = DocumentModels.GetValidAc322DocumentModel();
            var validCapabilityTeam = ac322Document.TargetSubstructure.Children.First();

            ac322Document.SetCapabilityTeam(validCapabilityTeam);

            Assert.AreEqual(validCapabilityTeam, ac322Document.CapabilityTeam);
        }

        /// <summary>
        /// Ensures <see cref="Ac322Document.SetCapabilityTeam"/> allows null values.
        /// </summary>
        [TestMethod]
        public void SetCapabilityTeam_Null_Stores()
        {
            var ac322Document = DocumentModels.GetValidAc322DocumentModel();

            ac322Document.SetCapabilityTeam(null);

            Assert.IsNull(ac322Document.CapabilityTeam);
        }

        /// <summary>
        /// Ensures <see cref="Ac322Document.SetCapabilityTeam"/> throws if set to a <see cref="Group"/> which is not a
        /// child of <see cref="ImsDocument.TargetSubstructure"/>.
        /// </summary>
        [TestMethod]
        public void SetCapabilityTeam_IncorrectParent_Throws()
        {
            // Create a new group that is not a child of the target substructure of the document.
            var invalidCapabilityTeam = GroupModels.GetValidGroupMock(99999).Object;
            var ac322Document = DocumentModels.GetValidAc322DocumentModel();

            try
            {
                ac322Document.SetCapabilityTeam(invalidCapabilityTeam);
                Assert.Fail($"{nameof(ParentGroupMismatchException)} not thrown.");
            }
            catch (ParentGroupMismatchException exception)
            {
                Assert.AreEqual(invalidCapabilityTeam, exception.InvalidChild);
                Assert.AreEqual(ac322Document.TargetSubstructure, exception.RequiredParent);
            }
        }

        /// <summary>
        /// Ensures <see cref="Ac322Document.SetCapabilityTeam"/> resets <see cref="Ac322Document.SubordinateGroup"/>
        /// to a null value when changed.
        /// </summary>
        [TestMethod]
        public void SetCapabilityTeam_Set_ResetsSubordinateGroup()
        {
            var ac322Document = DocumentModels.GetValidAc322DocumentModel();

            ac322Document.SetCapabilityTeam(null);

            Assert.IsNull(ac322Document.SubordinateGroup);
        }

        /// <summary>
        /// Ensures <see cref="Ac322Document.SetSubordinateGroup"/> can be set to a valid value.
        /// </summary>
        [TestMethod]
        public void SetSubordinateGroup_ValidGroup_Stores()
        {
            var ac322Document = DocumentModels.GetValidAc322DocumentModel();
            var validSubordinateGroup = ac322Document.CapabilityTeam.Children.First();

            ac322Document.SetSubordinateGroup(validSubordinateGroup);

            Assert.AreEqual(validSubordinateGroup, ac322Document.SubordinateGroup);
        }

        /// <summary>
        /// Ensures <see cref="Ac322Document.SetSubordinateGroup"/> throws if set to a group when
        /// <see cref="Ac322Document.CapabilityTeam"/> is null.
        /// </summary>
        [TestMethod]
        public void SetSubordinateGroup_NullCapabilityTeam_Throws()
        {
            var ac322Document = DocumentModels.GetValidAc322DocumentModel();
            ac322Document.SetCapabilityTeam(null);

            try
            {
                ac322Document.SetSubordinateGroup(GroupModels.GetValidGroup());
                Assert.Fail($"{nameof(MissingCapabilityTeamException)} not thrown.");
            }
            catch (MissingCapabilityTeamException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Ensures <see cref="Ac322Document.SetSubordinateGroup"/> allows null values.
        /// </summary>
        [TestMethod]
        public void SetSubordinateGroup_Null_Stores()
        {
            var ac322Document = DocumentModels.GetValidAc322DocumentModel();

            ac322Document.SetSubordinateGroup(null);

            Assert.IsNull(ac322Document.SubordinateGroup);
        }

        /// <summary>
        /// Ensures <see cref="Ac322Document.SetSubordinateGroup"/> throws if set to a <see cref="Group"/> which is not
        /// a child of <see cref="Ac322Document.CapabilityTeam"/>.
        /// </summary>
        [TestMethod]
        public void SetSubordinateGroup_IncorrectParent_Throws()
        {
            // Create a new group that is not a child of the capability team of the document.
            var invalidSubordinateGroup = GroupModels.GetValidGroupMock(99999).Object;
            var ac322Document = DocumentModels.GetValidAc322DocumentModel();

            try
            {
                ac322Document.SetSubordinateGroup(invalidSubordinateGroup);
                Assert.Fail($"{nameof(ParentGroupMismatchException)} not thrown.");
            }
            catch (ParentGroupMismatchException exception)
            {
                Assert.AreEqual(invalidSubordinateGroup, exception.InvalidChild);
                Assert.AreEqual(ac322Document.CapabilityTeam, exception.RequiredParent);
            }
        }
    }
}
