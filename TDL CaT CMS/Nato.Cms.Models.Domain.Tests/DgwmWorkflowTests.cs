using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain.DGWMWorkflow;
using Nato.Cms.Models.Domain.Tests.MockModels;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the dgwmWorkflow object
    /// </summary>
    [TestClass]
    public class DgwmWorkflowTests
    {
        /// <summary>
        /// Test that providing a null object to the constructor throws an argument null exception
        /// </summary>
        [TestMethod]
        public void TestConstructorNullDocument()
        {
            try
            {
                var workflow = new DgwmWorkflow(null);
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
        public void TestConstructorUnsavedDocument()
        {
            try
            {
                var workflow = new DgwmWorkflow(new ImsDocument());
                Assert.Fail(); //If the test has got this far, the argument exception was not thrown. Fail.
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual("Document has not yet been created.", ex.Message);
            }
        }

        [TestMethod]
        public void TestIncreaseUserPosition()
        {
            var workflow = new DgwmWorkflow(DocumentModels.GetValidImsDocument());
            try
            {
                workflow.IncreaseReviewerOrder(1);
                Assert.Fail(); //Not implemented not thrown
            }
            catch (NotImplementedException ex)
            {
                Assert.AreEqual(ex.GetType(), Type.GetType("NotImplementedException"));
            }
        
        }




    }
}
