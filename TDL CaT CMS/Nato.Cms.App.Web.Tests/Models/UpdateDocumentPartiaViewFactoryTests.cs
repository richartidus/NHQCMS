using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Documents;

namespace Nato.Cms.App.Web.Tests.Models
{
    /// <summary>
    /// Tests for the <see cref="UpdateDocumentPartialViewFactory"/> class.
    /// </summary>
    [TestClass]
    public class UpdateDocumentPartiaViewFactoryTests
    {
        /// <summary>
        /// Ensures that providing null to the
        /// <see cref="UpdateDocumentPartialViewFactory.GetViewForDocument(Domain.Models.Revision)"/>
        /// throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void GetPartialViewForDocument_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var factory = new UpdateDocumentPartialViewFactory(null, null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("revision", exception.ParamName);
            }
        }
    }
}
