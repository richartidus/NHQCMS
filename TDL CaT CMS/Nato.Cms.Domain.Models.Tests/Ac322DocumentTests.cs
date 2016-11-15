using System;
using System.Collections.Generic;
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

        /// <summary>
        /// Ensures <see cref="Ac322Document.DocumentHeader"/> returns a correctly formatted header string for a
        /// document that has a board level <see cref="ImsDocument.TargetSubstructure"/> and no
        /// <see cref="Ac322Document.CapabilityTeam"/> or <see cref="Ac322Document.SubordinateGroup"/>.
        /// </summary>
        [TestMethod]
        public void DocumentHeader_BoardDocument_CorrectFormat()
        {
            var boardLevelGroup = GroupModels.GetValidBoardGroup();
            var expectedHeaderString = boardLevelGroup.GetGroupDocumentName();

            var ac322Document = GetAc322DocumentForTargetSubstructure(boardLevelGroup);

            Assert.AreEqual(expectedHeaderString, ac322Document.DocumentHeader);
        }

        /// <summary>
        /// Ensures <see cref="Ac322Document.DocumentHeader"/> returns a correctly formatted header string for a
        /// document that has a CaP level <see cref="ImsDocument.TargetSubstructure"/> and no
        /// <see cref="Ac322Document.CapabilityTeam"/> or <see cref="Ac322Document.SubordinateGroup"/>.
        /// </summary>
        [TestMethod]
        public void DocumentHeader_CapDocument_CorrectFormat()
        {
            var boardLevelGroup = GroupModels.GetValidBoardGroup();

            var capLevelGroupMock = GroupModels.GetValidGroupMock(2);
            capLevelGroupMock.Object.GroupType = GroupType.CAP;
            capLevelGroupMock.SetupGet(group => group.Parent).Returns(boardLevelGroup);

            var expectedHeaderString =
                $"{boardLevelGroup.GetGroupDocumentName()}\r\n" +
                $"{capLevelGroupMock.Object.GetGroupDocumentName()}";

            var ac322Document = GetAc322DocumentForTargetSubstructure(capLevelGroupMock.Object);

            Assert.AreEqual(expectedHeaderString, ac322Document.DocumentHeader);
        }

        /// <summary>
        /// Ensures <see cref="Ac322Document.DocumentHeader"/> returns a correctly formatted header string for a
        /// document that has a <see cref="Ac322Document.CapabilityTeam"/> but no
        /// <see cref="Ac322Document.SubordinateGroup"/>.
        /// </summary>
        [TestMethod]
        public void DocumentHeader_CapabilityTeamDocument_CorrectFormat()
        {
            var boardLevelGroup = GroupModels.GetValidBoardGroup();
            var capabilityTeamGroup = GroupModels.GetValidCapabilityTeamGroup();

            var capLevelGroupMock = GroupModels.GetValidGroupMock(2);
            capLevelGroupMock.Object.GroupType = GroupType.CAP;
            capLevelGroupMock.SetupGet(group => group.Parent).Returns(boardLevelGroup);
            capLevelGroupMock.SetupGet(group => group.Children).Returns(new List<Group> { capabilityTeamGroup });

            var expectedHeaderString =
                $"{boardLevelGroup.GetGroupDocumentName()}\r\n" +
                $"{capLevelGroupMock.Object.GetGroupDocumentName()}\r\n" +
                $"{capabilityTeamGroup.GetGroupDocumentName()}";

            var ac322Document = GetAc322DocumentForTargetSubstructure(capLevelGroupMock.Object);
            ac322Document.SetCapabilityTeam(capabilityTeamGroup);

            Assert.AreEqual(expectedHeaderString, ac322Document.DocumentHeader);
        }

        /// <summary>
        /// Ensures <see cref="Ac322Document.DocumentHeader"/> returns a correctly formatted header string for a
        /// document that has a <see cref="Ac322Document.SubordinateGroup"/>.
        /// </summary>
        [TestMethod]
        public void DocumentHeader_SubordinateGroupDocument_CorrectFormat()
        {
            var subordinateGroup = GroupModels.GetValidGroup();
            subordinateGroup.FullName = "Subordinate Group Full Name";

            var boardLevelGroup = GroupModels.GetValidBoardGroup();
            boardLevelGroup.Children.Add(subordinateGroup);

            var capabilityTeamGroup = GroupModels.GetValidCapabilityTeamGroup();

            var capLevelGroupMock = GroupModels.GetValidGroupMock(2);
            capLevelGroupMock.Object.GroupType = GroupType.CAP;
            capLevelGroupMock.SetupGet(group => group.Parent).Returns(boardLevelGroup);
            capLevelGroupMock.SetupGet(group => group.Children).Returns(new List<Group> { capabilityTeamGroup });

            var expectedHeaderString =
                $"{boardLevelGroup.GetGroupDocumentName()}\r\n" +
                $"{capLevelGroupMock.Object.GetGroupDocumentName()}\r\n" +
                $"{capabilityTeamGroup.GetGroupDocumentName()}\r\n" +
                "IN\r\n" +
                $"{subordinateGroup.GetGroupDocumentName()} SESSION";

            var ac322Document = GetAc322DocumentForTargetSubstructure(capLevelGroupMock.Object);
            ac322Document.SetCapabilityTeam(capabilityTeamGroup);
            ac322Document.SetSubordinateGroup(subordinateGroup);

            Assert.AreEqual(expectedHeaderString, ac322Document.DocumentHeader);
        }

        /// <summary>
        /// Ensures <see cref="ImsDocument.FormattedActionOfficers"/> returns a correctly formatted name for a military
        /// user.
        /// </summary>
        /// <remarks>
        /// Format is: {Rank} {Initial}. {Surname}, {NATION-ABREV} {SERVICE-ABREV} (ext {last 4 of phone number})
        /// </remarks>
        [TestMethod]
        public void FormattedActionOfficers_ValidMilitaryUser_CorrectFormat()
        {
            // Create a military user.
            var militaryUser = UserModels.GetValidUser();
            militaryUser.SubStatus = SubStatuses.Military;
            militaryUser.AssociatedBody = DocumentOwnerModels.GetValidSupportStaff();

            // Create the correctly formatted Action Officer string.
            var expectedFormattedString = string.Format(
                "{0} {1}. {2}, {3} {4} (ext {5})",
                militaryUser.NatoRankTitle.Name,
                militaryUser.FirstName[0],
                militaryUser.LastName,
                militaryUser.Nationality.Abbreviation,
                militaryUser.MilitaryService.Abbreviation,
                militaryUser.Phone.Substring(Math.Max(0, militaryUser.Phone.Length - 4)));

            // Create the AC/322 document and add the above user as an Action Officer.
            var ac322Document = DocumentModels.GetValidAc322DocumentModel();
            ac322Document.ActionOfficers = new List<User> { militaryUser };

            // Assert name is correctly formatted.
            Assert.AreEqual(expectedFormattedString, ac322Document.FormattedActionOfficers());
        }

        /// <summary>
        /// Ensures <see cref="ImsDocument.FormattedActionOfficers"/> returns a correctly formatted name for a
        /// non-military user.
        /// </summary>
        /// <remarks>
        /// Format is: {Initial}. {Surname}, {NATION-ABREV} CIV (ext {last 4 of phone number})
        /// </remarks>
        [TestMethod]
        public void FormattedActionOfficers_ValidNonMilitaryUser_CorrectFormat()
        {
            // Create a non-military user.
            var nonMilitaryUser = UserModels.GetValidUser();
            nonMilitaryUser.SubStatus = SubStatuses.Civilian;

            // Create the correctly formatted Action Officer string.
            var expectedFormattedString = string.Format(
                "{0}. {1}, {2} CIV (ext {3})",
                nonMilitaryUser.FirstName[0],
                nonMilitaryUser.LastName,
                nonMilitaryUser.Nationality.Abbreviation,
                nonMilitaryUser.Phone.Substring(Math.Max(0, nonMilitaryUser.Phone.Length - 4)));

            // Create the AC/322 document and add the above user as an Action Officer.
            var ac322Document = DocumentModels.GetValidAc322DocumentModel();
            ac322Document.ActionOfficers = new List<User> { nonMilitaryUser };

            // Assert name is correctly formatted.
            Assert.AreEqual(expectedFormattedString, ac322Document.FormattedActionOfficers());
        }

        /// <summary>
        /// Gets <see cref="DocumentModels.GetValidAc322DocumentModel"/> but for the provided target substructure.
        /// </summary>
        /// <param name="targetSubstructure">Target substructure the document should have.</param>
        /// <returns>Create document object.</returns>
        private static Ac322Document GetAc322DocumentForTargetSubstructure(Group targetSubstructure)
        {
            return new Ac322Document(
                DocumentModels.GetValidAc322DocumentModel().Year,
                DocumentModels.GetValidAc322DocumentModel().Number,
                DocumentModels.GetValidAc322DocumentModel().SubType,
                DocumentModels.GetValidAc322DocumentModel().Owner,
                targetSubstructure,
                DocumentModels.GetValidAc322DocumentModel().OriginatingUser,
                DocumentModels.GetValidAc322DocumentModel().DocumentNumberBase,
                DocumentModels.GetValidAc322DocumentModel().Originator,
                DocumentModels.GetValidAc322DocumentModel().Type,
                DocumentModels.GetValidAc322DocumentModel().Id);
        }
    }
}
