using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Unit tests for the <see cref="BaseActionItem"/> domain model.
    /// </summary>
    [TestClass]
    public class BaseActionItemTests
    {
        /// <summary>
        /// Ensures <see cref="BaseActionItem.Number"/> stores a valid value.
        /// </summary>
        [TestMethod]
        public void Number_Valid_Stores()
        {
            const int expectedNumber = 10;
            var actionItem = GetDerivedBaseActionItem();

            actionItem.Number = expectedNumber;

            Assert.AreEqual(expectedNumber, actionItem.Number);
        }

        /// <summary>
        /// Ensures <see cref="BaseActionItem.Action"/> throws if a null value is provided.
        /// </summary>
        [TestMethod]
        public void Action_Null_Throws()
        {
            var actionItem = GetDerivedBaseActionItem();

            try
            {
                actionItem.Action = null;
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual(nameof(BaseActionItem.Action), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="BaseActionItem.Action"/> throws if white-space is provided.
        /// </summary>
        [TestMethod]
        public void Action_WhiteSpace_Throws()
        {
            var actionItem = GetDerivedBaseActionItem();
            var whiteSpaceValues = new[]
            {
                " ",
                "      ",
                "          \n\r         "
            };

            foreach (var whiteSpaceValue in whiteSpaceValues)
            {
                try
                {
                    actionItem.Action = whiteSpaceValue;
                    Assert.Fail($"{nameof(ArgumentException)} not thrown for value '{whiteSpaceValue}'.");
                }
                catch (ArgumentException exception)
                {
                    Assert.AreEqual(nameof(BaseActionItem.Action), exception.ParamName);
                }
            }
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.Action"/> trims any trailing white space.
        /// </summary>
        [TestMethod]
        public void Action_TrailingWhiteSpace_Trims()
        {
            const string expectedValue = "Test Action";
            var actionItem = GetDerivedBaseActionItem();
            var untrimmedValues = new[]
            {
                $"                         {expectedValue}",
                $"{expectedValue}               ",
                $"        {expectedValue}    ",
                $"{expectedValue}\r\n"
            };

            foreach (var untrimmedValue in untrimmedValues)
            {
                actionItem.Action = untrimmedValue;
                Assert.AreEqual(expectedValue, actionItem.Action);
            }
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.Action"/> stores if a valid value is provided.
        /// </summary>
        [TestMethod]
        public void Action_Valid_Stores()
        {
            const string expectedValue = "Test Action";
            var actionItem = GetDerivedBaseActionItem();

            actionItem.Action = expectedValue;

            Assert.AreEqual(expectedValue, actionItem.Action);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.Deadline"/> throws if a default date is provided.
        /// </summary>
        [TestMethod]
        public void Deadline_Default_Throws()
        {
            var actionItem = GetDerivedBaseActionItem();

            try
            {
                actionItem.Deadline = default(DateTimeOffset);
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual(nameof(BaseActionItem.Deadline), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.Deadline"/> stores if a valid date is provided.
        /// </summary>
        [TestMethod]
        public void Deadline_Valid_Stores()
        {
            var actionItem = GetDerivedBaseActionItem();
            var expectedDateTime = new DateTimeOffset(2016, 07, 27, 14, 15, 0, TimeSpan.Zero);

            actionItem.Deadline = expectedDateTime;

            Assert.AreEqual(expectedDateTime, actionItem.Deadline);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.SilentProcedure"/> defaults to false for a new item.
        /// </summary>
        [TestMethod]
        public void SilentProcedure_NewActionItem_False()
        {
            var actionItem = GetDerivedBaseActionItem();

            Assert.IsFalse(actionItem.SilentProcedure);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.SilentProcedure"/> stores if a valid value is provided.
        /// </summary>
        [TestMethod]
        public void SilentProcedure_Valid_Stores()
        {
            var actionItem = GetDerivedBaseActionItem();

            actionItem.SilentProcedure = true;

            Assert.IsTrue(actionItem.SilentProcedure);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.Status"/> defaults to <see cref="ActionItemStatus.Closed"/> for a new
        /// item.
        /// </summary>
        [TestMethod]
        public void Status_NewActionItem_Open()
        {
            var actionItem = GetDerivedBaseActionItem();

            Assert.AreEqual(ActionItemStatus.Open, actionItem.Status);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.Status"/> stores if a valid value is provided.
        /// </summary>
        [TestMethod]
        public void Status_Valid_Stores()
        {
            const ActionItemStatus expectedStatus = ActionItemStatus.Closed;
            var actionItem = GetDerivedBaseActionItem();

            actionItem.Status = expectedStatus;

            Assert.AreEqual(expectedStatus, actionItem.Status);
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.IncludedActionees"/> only returns actionees which are
        /// <see cref="ActioneeInclusionType.Included"/>.
        /// </summary>
        [TestMethod]
        public void IncludedActionees_IncludedAndExemeptActionees_OnlyIncluded()
        {
            // Create list of actionees we expect the method to return.
            var expectedIncludedActionees = new DocumentOwner[]
            {
                DocumentOwnerModels.GetValidSupportStaff(1),
                DocumentOwnerModels.GetValidNatoBody(2)
            };

            // Create list of actionees we don't expect the method to return (to ensure method filters correctly).
            var exemptActionees = new DocumentOwner[]
            {
                NationModels.GetValidNation(3)
            };

            // Create the action item that will be used in the test.
            var actionItemMock = GetBaseActionItemMock();
            var actionItemObject = actionItemMock.Object;

            // Convert above lists of DocumentOwner to ActionItemActionees.
            var actionItemActionees = new List<ActionItemActionee>();
            actionItemActionees.AddRange(expectedIncludedActionees.Select(actionee =>
                new ActionItemActionee(actionItemObject, actionee, ActioneeInclusionType.Included)));
            actionItemActionees.AddRange(exemptActionees.Select(actionee =>
                new ActionItemActionee(actionItemObject, actionee, ActioneeInclusionType.Exempt)));

            // Assign all the actionees to the action item.
            actionItemMock.Setup(actionItem => actionItem.Actionees).Returns(actionItemActionees);

            // Call the property to get the actionees.
            var includedActionees = actionItemObject.IncludedActionees;

            // Assert only the included actionees are returned.
            CollectionAssert.AreEqual(expectedIncludedActionees, includedActionees.ToList());
        }

        /// <summary>
        /// Ensures that <see cref="BaseActionItem.ExemptActionees"/> only returns actionees which are
        /// <see cref="ActioneeInclusionType.Exempt"/>.
        /// </summary>
        [TestMethod]
        public void ExemptActionees_IncludedAndExemptActionees_OnlyExempt()
        {
            // Create list of actionees we expect the method to return.
            var expectedExemptActionees = new DocumentOwner[]
            {
                DocumentOwnerModels.GetValidNatoBody(1),
                NationModels.GetValidNation(2)
            };

            // Create list of actionees we don't expect the method to return (to ensure method filters correctly).
            var includedActionees = new DocumentOwner[]
            {
                NationModels.GetValidNation(3)
            };

            // Create the action item that will be used in the test.
            var actionItemMock = GetBaseActionItemMock();
            var actionItemObject = actionItemMock.Object;

            // Convert above lists of DocumentOwner to ActionItemActionees.
            var actionItemActionees = new List<ActionItemActionee>();
            actionItemActionees.AddRange(expectedExemptActionees.Select(actionee =>
                new ActionItemActionee(actionItemObject, actionee, ActioneeInclusionType.Exempt)));
            actionItemActionees.AddRange(includedActionees.Select(actionee =>
                new ActionItemActionee(actionItemObject, actionee, ActioneeInclusionType.Included)));

            // Assign all the actionees to the action item.
            actionItemMock.Setup(actionItem => actionItem.Actionees).Returns(actionItemActionees);

            // Call the property to get the actionees.
            var exemptActionees = actionItemObject.ExemptActionees;

            // Assert only the included actionees are returned.
            CollectionAssert.AreEqual(expectedExemptActionees, exemptActionees.ToList());
        }

        /// <summary>
        /// Gets a <see cref="BaseActionItem"/> derived using Moq for testing the abstract class.
        /// </summary>
        /// <returns>Derived <see cref="BaseActionItem"/>.</returns>
        private static BaseActionItem GetDerivedBaseActionItem()
        {
            return GetBaseActionItemMock().Object;
        }

        /// <summary>
        /// Gets a Moq object for <see cref="BaseActionItem"/>.
        /// </summary>
        /// <returns>Moq <see cref="BaseActionItem"/>.</returns>
        private static Mock<BaseActionItem> GetBaseActionItemMock()
        {
            return new Mock<BaseActionItem>();
        }
    }
}
