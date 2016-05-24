using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.Common.Exceptions;

namespace Nato.Cms.App.Web.Tests.Models
{
    /// <summary>
    /// Unit tests for <see cref="AccessRequestViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class AccessRequestViewModelBuilderTests
    {
        /// <summary>
        /// Ensures that <see cref="AccessRequestViewModelBuilder.Build"/> throws if
        /// <see cref="AccessRequestViewModelBuilder.SetViewModel"/> has not been called.
        /// </summary>
        [TestMethod]
        public void Build_SetViewModelNotCalled_Throws()
        {
            var builder = new AccessRequestViewModelBuilder();

            try
            {
                builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.IsTrue(exception.Message.Contains(nameof(AccessRequestViewModelBuilder.SetViewModel)));
            }
        }
    }
}
