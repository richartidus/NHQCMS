using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the Notification domain object
    /// </summary>
    [TestClass]
    public class Notification_Tests
    {
        /// <summary>
        /// Makes sure valid Messages can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidMessage_Test()
        {
            var validValues = new[]
            {
                "This is a test notification.", 
                "This notification notifies of something.", 
                "A new user has requested access."
            };

            var notification = new Notification();

            TestHelpers.AssignValidValuesToProperty_TestHelper(notification, validValues, x => x.Message);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the Message property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnMessage_Test()
        {
            const string expectedValue = "This is a test notification.";
            var untrimmedValues = new[]
            {
                " This is a test notification.", 
                "This is a test notification. ", 
                " This is a test notification. ", 
                "   This is a test notification.  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var notification = new Notification { Message = untrimmedValue };
                Assert.AreEqual(expectedValue, notification.Message);
            }
        }

        /// <summary>
        /// Makes sure valid Controllers can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidController_Test()
        {
            var validValues = new[]
            {
                "User", 
                "Administration", 
                "Group"
            };

            var notification = new Notification();

            TestHelpers.AssignValidValuesToProperty_TestHelper(notification, validValues, x => x.Controller);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the Controllers property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnController_Test()
        {
            const string expectedValue = "User";
            var untrimmedValues = new[]
            {
                " User", 
                "User ", 
                " User ", 
                "   User  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var notification = new Notification { Controller = untrimmedValue };
                Assert.AreEqual(expectedValue, notification.Controller);
            }
        }

        /// <summary>
        /// Makes sure valid Actions can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidAction_Test()
        {
            var validValues = new[]
            {
                "Create", 
                "Update", 
                "New"
            };

            var notification = new Notification();

            TestHelpers.AssignValidValuesToProperty_TestHelper(notification, validValues, x => x.Action);
        }

        /// <summary>
        /// Make sure whitespace is correctly trimmed from the Actions property
        /// </summary>
        [TestMethod]
        public void TrimWhiteSpaceOnAction_Test()
        {
            const string expectedValue = "Create";
            var untrimmedValues = new[]
            {
                " Create", 
                "Create ", 
                " Create ", 
                "   Create  "
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                var notification = new Notification { Action = untrimmedValue };
                Assert.AreEqual(expectedValue, notification.Action);
            }
        }

        /// <summary>
        /// Makes sure valid Times can be correctly set
        /// </summary>
        [TestMethod]
        public void ValidTime_Test()
        {
            var validValues = new[]
            {
                new DateTime(2014, 11, 5, 14, 39, 23), 
                new DateTime(2014, 11, 3, 13, 2, 3), 
                new DateTime(2014, 10, 21, 12, 12, 12), 
                new DateTime(2014, 9, 5, 9, 31, 21), 
                new DateTime(2014, 10, 11, 11, 12, 13)
            };

            var notification = new Notification();

            foreach (var value in validValues)
            {
                notification.Time = value;
                Assert.AreEqual(value, notification.Time);
            }
        }

        /// <summary>
        /// Makes sure the Read property is false for new notifications.
        /// </summary>
        [TestMethod]
        public void SetReadOnNew_Test()
        {
            var notification = new Notification();

            Assert.AreEqual(false, notification.Read);
        }

        /// <summary>
        /// Makes sure a notification can be marked as read.
        /// </summary>
        [TestMethod]
        public void SetRead_Test()
        {
            var notification = new Notification();

            notification.Read = true;

            Assert.AreEqual(true, notification.Read);
        }

        /// <summary>
        /// Makes sure that notifications can be correctly assigned a category.
        /// </summary>
        [TestMethod]
        public void SetCategory_Test()
        {
            var expectedCategory = Notification.Categories.Information;

            var notification = new Notification
            {
                Category = expectedCategory
            };

            Assert.AreEqual(expectedCategory, notification.Category);
        }
    }
}
