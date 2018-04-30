using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Editors.Collaborators;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Models.Collaborations
{
    /// <summary>
    /// Tests for <see cref="CollaboratorListViewModelItem"/>.
    /// </summary>
    [TestClass]
    public class CollaboratorListViewModelItemTests
    {
        /// <summary>
        /// Ensures that providing a null user will throw <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void CollaboratorListViewModelItem_GivenNullUser_ThrowsException()
        {
            try
            {
                var collaborator = new CollaboratorListViewModelItem(null, It.IsAny<CollaborationRight>());
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that the user Id is set when given a user Id to set.
        /// </summary>
        [TestMethod]
        public void CollaboratorListViewModelItem_GivenUserId_SetsUserId()
        {
            var mockUser = UserModels.GetValidUser(1);
            var collaborator = new CollaboratorListViewModelItem(mockUser, It.IsAny<CollaborationRight>());
            Assert.AreEqual(mockUser.Id, collaborator.UserId);
        }

        /// <summary>
        /// Ensures that the user Display Name is set when given a valid user.
        /// </summary>
        [TestMethod]
        public void CollaboratorListViewModelItem_GivenDisplayName_SetsUserDisplayName()
        {
            var mockUser = UserModels.GetValidUser(1);
            var collaborator = new CollaboratorListViewModelItem(mockUser, It.IsAny<CollaborationRight>());
            Assert.AreEqual(mockUser.DisplayName, collaborator.DisplayName);
        }

        /// <summary>
        /// Ensures that the user Collaboration Right is set when given a valid user.
        /// </summary>
        [TestMethod]
        public void CollaboratorListViewModelItem_GivenCollaborationRight_SetsUserCollaborationRight()
        {
            var mockUser = UserModels.GetValidUser(1);
            CollaborationRight collaborationRight = It.IsAny<CollaborationRight>();
            var collaborator = new CollaboratorListViewModelItem(mockUser, collaborationRight);
            Assert.AreEqual(collaborationRight, collaborator.CollaborationRight);
        }

        /// <summary>
        /// Ensures that the user Status is set when given a valid user.
        /// </summary>
        [TestMethod]
        public void CollaboratorListViewModelItem_GivenStatus_SetsUserStatus()
        {
            var mockUser = UserModels.GetValidUser(1);
            var status = mockUser.GetUserStatus();
            var collaborator = new CollaboratorListViewModelItem(mockUser, It.IsAny<CollaborationRight>());
            Assert.AreEqual(status, collaborator.Status);
        }
    }
}