using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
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

            var selectList = builder
                .SetAccessRequest(request)
                .Build();

            Assert.IsFalse(selectList.Any());
        }
    }
}
