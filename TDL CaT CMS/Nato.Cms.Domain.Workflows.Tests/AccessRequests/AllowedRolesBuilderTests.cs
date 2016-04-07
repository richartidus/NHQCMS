using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Workflows.AccessRequests;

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
    }
}
