using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Services.Tests.MockModels;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.Domain.Services.Tests.PermissionService
{
    /// <summary>
    /// Tests for the service for checking permissions between users and revisions.
    /// </summary>
    [TestClass]
    public class RevisionPermissionService_Tests
    {
        /// <summary>
        /// Ensures that a user can view a revision if they are in the revisions group.
        /// </summary>
        [TestMethod]
        public void UserGroupValid_Test()
        {
            var revisionPermissionService = new RevisionPermissionService(
                RevisionModels.GetValidRevision(), SystemUserModels.GetValidSystemUser());

            revisionPermissionService.CheckUserCanView();
            //If an exception is not thrown, user's group is valid.
        }

        /// <summary>
        /// Ensures that CheckUserCanView throws if the user is not in the group the revision belongs to.
        /// </summary>
        [TestMethod]
        public void UserGroupInvalid_Test()
        {
            var revision = RevisionModels.GetValidRevision();
            RevisionModels.SetMockRevisionGroup(revision, GroupModels.GetInvalidGroup());
            var revisionPermissionService = new RevisionPermissionService(revision, SystemUserModels.GetValidSystemUser());

            try
            {
                revisionPermissionService.CheckUserCanView();
                Assert.Fail("GroupPermissionException was not thrown.");
            }
            catch (GroupPermissionException) { } //This should happen.
        }

        /// <summary>
        /// Ensures that a user can view a revision with the same releasability as their nationality.
        /// </summary>
        [TestMethod]
        public void UserReleasabilityValid_Test()
        {
            var revisionPermissionService = new RevisionPermissionService(
                RevisionModels.GetValidRevision(), SystemUserModels.GetValidSystemUser());

            revisionPermissionService.CheckUserCanView();
            //If an exception is not thrown, user's releasability is valid.
        }

        /// <summary>
        /// Ensures that CheckUserCanView throws if the users nationality is not the correct releasability.
        /// </summary>
        [TestMethod]
        public void UserReleasabilityInvalid_Test()
        {
            var revision = RevisionModels.GetValidRevision();
            RevisionModels.SetMockRevisionReleasability(revision, ReleasabilityModels.GetInvalidReleasability());

            var revisionPermissionService = new RevisionPermissionService(revision, SystemUserModels.GetValidSystemUser());

            try
            {
                revisionPermissionService.CheckUserCanView();
                Assert.Fail("ReleasabilityPermissionException was not thrown.");
            }
            catch (ReleasabilityPermissionException) { } //This should happen.
        }
    }
}
