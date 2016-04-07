using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Workflows.AccessRequests;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Unit tests for <see cref="AllowedRolesBuilder"/>.
    /// </summary>
    [TestClass]
    public class AllowedRolesBuilderTests
    {
        /// <summary>
        /// Ensures that <see cref="AllowedRolesBuilder.Build"/> returns no
        /// roles if a blank or new request object is provided.
        /// </summary>
        [TestMethod]
        public void Build_BlankRequest_NoRoles()
        {
            var request = new AccessRequest();
            var builder = new AllowedRolesBuilder();

            var allowedRoles = builder
                .SetAccessRequest(request)
                .Build();

            Assert.IsFalse(allowedRoles.Any());
        }

        /// <summary>
        /// Ensures that <see cref="AllowedRolesBuilder.Build"/> throws an exception
        /// if <see cref="AllowedRolesBuilder.SetAccessRequest"/> has not been called
        /// or is set to null.
        /// </summary>
        [TestMethod]
        public void Build_NullRequest_Throws()
        {
            var builder = new AllowedRolesBuilder();

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.IsTrue(exception.Message.Contains(nameof(AllowedRolesBuilder.SetAccessRequest)));
            }
        }

        /// <summary>
        /// Ensures that <see cref="AllowedRolesBuilder.Build"/> only returns the
        /// Head of Delegation role if the request is non-NATO and there is no
        /// existing HoD for the nationality in the group.
        /// </summary>
        [TestMethod]
        public void Build_NonNatoRequestWithNoExistingHod_OnlyHod()
        {
            var request = new AccessRequest
            {
                Status = User.Statuses.Industry,
                GroupId = GroupModels.GetValidGroup().Id,
                NationId = NationModels.GetValidNation().Id
            };
            var builder = new AllowedRolesBuilder();

            var allowedRoles = builder
                .SetAccessRequest(request)
                .Build();

            var singleRole = allowedRoles.Single();
            Assert.AreEqual(Role.NatoHeadOfDelegation, singleRole);
        }
    }
}
