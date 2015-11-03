using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain.DGWMWorkflow;

namespace Nato.Cms.Models.Domain.Tests
{
    [TestClass]
    public class DgwmWorkflowProcessTests
    {
        /// <summary>
        /// Test that providing a null object to the constructor throws an argument null exception
        /// </summary>
        [TestMethod]
        public void TestConstructorWorkflowProcessNullDocument()
        {
            try
            {
                var doc = default(ImsDocument);
                var workflow = new DgwmWorkflowProcess(doc);
                Assert.Fail(); //If the test has got this far, the argument null exception was not thrown. Fail.
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("document", ex.ParamName);
            }
        }

        /// <summary>
        /// Test that providing a new document, that has not yet been saved, throws an argument exception
        /// </summary>
        [TestMethod]
        public void TestConstructorWorkflowProcessUnsavedDocument()
        {
            try
            {
                var workflow = new DgwmWorkflowProcess(new ImsDocument());
                Assert.Fail(); //If the test has got this far, the argument exception was not thrown. Fail.
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual("Document has not yet been created.", ex.Message);
            }
        }
    }
}
