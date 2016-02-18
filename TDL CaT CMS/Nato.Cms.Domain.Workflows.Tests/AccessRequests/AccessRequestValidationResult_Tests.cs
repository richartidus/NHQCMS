using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Workflows.AccessRequests;

namespace Nato.Cms.Domain.Workflows.Tests.AccessRequests
{
    /// <summary>
    /// Tests for the AccessRequestValidationResult class.
    /// </summary>
    [TestClass]
    public class AccessRequestValidationResult_Tests
    {
        /// <summary>
        /// Ensures a new validation result returns a result which is valid.
        /// </summary>
        [TestMethod]
        public void NewValidationResult_Test()
        {
            var result = new AccessRequestValidationResult();

            Assert.IsTrue(result.IsValid);
        }

        /// <summary>
        /// Ensures that a global error can be added to the result.
        /// </summary>
        [TestMethod]
        public void AddGlobalError_Test()
        {
            const string TEST_FIELD_ERROR = "Test Error";
            var result = new AccessRequestValidationResult();

            result.AddGlobalError(TEST_FIELD_ERROR);

            Assert.AreEqual(1, result.GlobalErrors.Count);
            Assert.IsTrue(result.GlobalErrors.Contains(TEST_FIELD_ERROR));
        }

        /// <summary>
        /// Ensures that adding an global error makes the result invalid.
        /// </summary>
        [TestMethod]
        public void GlobalErrorMakesResultInvalid_Test()
        {
            var result = new AccessRequestValidationResult();

            result.AddGlobalError("Test Error");

            Assert.IsFalse(result.IsValid);
        }

        /// <summary>
        /// Ensures an invalid field (key/message) can be added to the result.
        /// </summary>
        [TestMethod]
        public void AddFieldError_Test()
        {
            const string TEST_FIELD_KEY = "TestKey";
            const string TEST_FIELD_ERROR = "Test Error";
            var result = new AccessRequestValidationResult();

            result.AddFieldError(TEST_FIELD_KEY, TEST_FIELD_ERROR);

            Assert.AreEqual(1, result.InvalidFields.Count);
            Assert.AreEqual(TEST_FIELD_ERROR, result.InvalidFields[TEST_FIELD_KEY]);
        }

        /// <summary>
        /// Ensures that adding a field error makes the result invalid.
        /// </summary>
        [TestMethod]
        public void FieldErrorMakesResultInvalid_Test()
        {
            var result = new AccessRequestValidationResult();

            result.AddFieldError("TestKey", "Test Error");

            Assert.IsFalse(result.IsValid);
        }
    }
}
