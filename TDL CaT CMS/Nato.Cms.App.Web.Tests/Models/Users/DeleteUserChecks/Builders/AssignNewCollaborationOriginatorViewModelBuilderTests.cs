using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.Collaborations;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="AssignNewCollaborationOriginatorViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class AssignNewCollaborationOriginatorViewModelBuilderTests
    {
        /// <summary>
        /// Ensures that when you call <see cref="AssignNewCollaborationOriginatorViewModelBuilder.Build"/>, without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var viewModel = new AssignNewCollaborationOriginatorViewModelBuilder()
                    .SetCollaboration(DocumentCollaborationModels.GetCollaboration(DateTime.Today))
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="AssignNewCollaborationOriginatorViewModelBuilder.Build"/> and setting the <see cref="User"/>, it sets the <see cref="User"/> in the <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_SettingUser_SetsUser()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var viewModel = new AssignNewCollaborationOriginatorViewModelBuilder()
                .SetCollaboration(DocumentCollaborationModels.GetCollaboration(DateTime.Today))
                .SetUser(user)
                .Build();

            Assert.AreEqual(user.Id, viewModel.UserId);
        }

        /// <summary>
        /// Ensures that when you call <see cref="AssignNewCollaborationOriginatorViewModelBuilder.Build"/>, without setting the <see cref="DocumentCollaboration"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingDocument_ThrowsBuilderException()
        {
            try
            {
                var viewModel = new AssignNewCollaborationOriginatorViewModelBuilder()
                    .SetUser(UserModels.GetValidUserWithAccount(1))
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_collaboration", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="AssignNewCollaborationOriginatorViewModelBuilder.Build"/> and setting the <see cref="DocumentCollaboration"/>, it sets the <see cref="DocumentCollaboration"/> in the <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_SettingCollaboration_SetsDocument()
        {
            var collaboration = DocumentCollaborationModels.GetCollaboration(DateTime.Today);
            var viewModel = new AssignNewCollaborationOriginatorViewModelBuilder()
                .SetCollaboration(collaboration)
                .SetUser(UserModels.GetValidUserWithAccount(1))
                .Build();

            Assert.AreEqual(collaboration.Id, viewModel.ContextId);
        }

        /// <summary>
        /// Gets a list of <see cref="User"/>s for use in tests.
        /// </summary>
        /// <returns>A list of <see cref="User"/>s for use in tests.</returns>
        private List<User> GetListOfUsers()
        {
            return new List<User>()
            {
                UserModels.GetValidUserWithAccount(1),
                UserModels.GetValidUserWithAccount(2),
                UserModels.GetValidUserWithAccount(3)
            };
        }
    }
}
