using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Ims.Models;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.Domain.Services.Tests.DocumentService.MetadataSynchronization.Ims.Models
{
    /// <summary>
    /// Tests for the <see cref="Ac322MetadataModel" />.
    /// </summary>
    [TestClass]
    public class Ac322MetadataModel_Tests
    {
        /// <summary>
        /// Ensures that the <see cref="Ac322MetadataModel.Ac322GroupIdentification"/> property returns <see cref="Group.Name"/>
        /// when <see cref="Group.FullName"/> is null.
        /// </summary>
        [TestMethod]
        public void Ac322GroupIdentification_NullFullName_Test()
        {
            var group = GroupModels.GetValidCapabilityTeam();
            group.FullName = null;

            var mockDocument = new Mock<Ac322Document>();
            mockDocument.Setup(document => document.SubmittedTo()).Returns(group);

            var metadataModel = new Ac322MetadataModel(mockDocument.Object);

            Assert.AreEqual(GroupModels.GetValidCapabilityTeam().Name, metadataModel.Ac322GroupIdentification);
        }

        /// <summary>
        /// Ensures that the <see cref="Ac322MetadataModel.Ac322GroupIdentification"/> property returns <see cref="Group.Name"/>
        /// when <see cref="Group.FullName"/> is white space.
        /// </summary>
        [TestMethod]
        public void Ac322GroupIdentification_WhitespaceFullName_Test()
        {
            var group = GroupModels.GetValidCapabilityTeam();
            group.FullName = "   \n\r   ";

            var mockDocument = new Mock<Ac322Document>();
            mockDocument.Setup(document => document.SubmittedTo()).Returns(group);

            var metadataModel = new Ac322MetadataModel(mockDocument.Object);

            Assert.AreEqual(GroupModels.GetValidCapabilityTeam().Name, metadataModel.Ac322GroupIdentification);
        }

        /// <summary>
        /// Ensures that the <see cref="Ac322MetadataModel.Ac322GroupIdentification"/> property returns <see cref="Group.FullName"/>
        /// when it contains a string which is not null or whitespace.
        /// </summary>
        [TestMethod]
        public void Ac322GroupIdentification_ValidFullName_Test()
        {
            var group = GroupModels.GetValidCapabilityTeam();

            var mockDocument = new Mock<Ac322Document>();
            mockDocument.Setup(document => document.SubmittedTo()).Returns(group);

            var metadataModel = new Ac322MetadataModel(mockDocument.Object);

            Assert.AreEqual(GroupModels.GetValidCapabilityTeam().FullName, metadataModel.Ac322GroupIdentification);
        }

        /// <summary>
        /// Ensures that the <see cref="Ac322MetadataModel.Ac322GroupIdentification"/> property returns
        /// both the parent group name and the group submitted to name.
        /// </summary>
        [TestMethod]
        public void Ac322GroupIdentification_WithParentGroup_Test()
        {
            const string PARENT_GROUP_NAME = "Parent";
            const string PARENT_GROUP_FULLNAME = "Parent Group Full Name";

            var expectedGroupNames = string.Format(
                "{0}\n{1}",
                PARENT_GROUP_FULLNAME,
                GroupModels.GetValidCapabilityTeam().FullName);

            var groupSubmittedTo = GroupModels.GetValidCapabilityTeam();
            var parentGroup = new NhqGroup(PARENT_GROUP_NAME, 2) { FullName = PARENT_GROUP_FULLNAME };
            groupSubmittedTo.ChangeParent(parentGroup);

            var mockDocument = new Mock<Ac322Document>();
            mockDocument.Setup(document => document.SubmittedTo()).Returns(groupSubmittedTo);

            var metadataModel = new Ac322MetadataModel(mockDocument.Object);

            Assert.AreEqual(expectedGroupNames, metadataModel.Ac322GroupIdentification);
        }

        /// <summary>
        /// Ensures that the <see cref="Ac322MetadataModel.Ac322GroupIdentification"/> property returns
        /// all parent group names and the group submitted to name.
        /// </summary>
        [TestMethod]
        public void Ac322GroupIdentification_WithMultipleParentGroups_Test()
        {
            const string PARENT_GROUP_NAME = "Parent";
            const string PARENT_GROUP_FULLNAME = "Parent Group Full Name";
            const string GRANDPARENT_GROUP_NAME = "Grand Parent";
            const string GRANDPARENT_GROUP_FULLNAME = "Grandparent Group Full Name";

            var expectedGroupNames = string.Format(
                "{0}\n" +
                "{1}\n" +
                "{2}",
                GRANDPARENT_GROUP_FULLNAME,
                PARENT_GROUP_FULLNAME,
                GroupModels.GetValidCapabilityTeam().FullName);

            var groupSubmittedTo = GroupModels.GetValidCapabilityTeam();
            var parentGroup = new NhqGroup(PARENT_GROUP_NAME, 2) { FullName = PARENT_GROUP_FULLNAME };
            var grandParentGroup = new NhqGroup(GRANDPARENT_GROUP_NAME, 3) { FullName = GRANDPARENT_GROUP_FULLNAME };

            parentGroup.ChangeParent(grandParentGroup);
            groupSubmittedTo.ChangeParent(parentGroup);

            var mockDocument = new Mock<Ac322Document>();
            mockDocument.Setup(document => document.SubmittedTo()).Returns(groupSubmittedTo);

            var metadataModel = new Ac322MetadataModel(mockDocument.Object);

            Assert.AreEqual(expectedGroupNames, metadataModel.Ac322GroupIdentification);
        }
    }
}
