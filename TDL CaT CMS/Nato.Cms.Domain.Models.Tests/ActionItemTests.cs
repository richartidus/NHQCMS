using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="ActionItem"/> domain model.
    /// </summary>
    [TestClass]
    public class ActionItemTests
    {
        /// <summary>
        /// Ensures <see cref="ActionItem.Number"/> stores a valid value.
        /// </summary>
        [TestMethod]
        public void Number_Valid_Stores()
        {
            const uint expectedNumber = 10;
            var actionItem = ActionItemModels.GetValidActionItem();

            actionItem.Number = expectedNumber;

            Assert.AreEqual(expectedNumber, actionItem.Number);
        }

        /// <summary>
        /// Ensures <see cref="ActionItem.FormattedNumber"/> returns a correctly formatted string.
        /// </summary>
        [TestMethod]
        public void FormattedNumber_ValidObject_Formats()
        {
            var actionItem = ActionItemModels.GetValidActionItem();
            var expectedString = $"{actionItem.Report.Meeting.Number:D2}/{actionItem.Number:D2}";

            var formattedNumber = actionItem.FormattedNumber;

            Assert.AreEqual(expectedString, formattedNumber);
        }

        /// <summary>
        /// Ensures <see cref="ActionItem.Action"/> throws if a null value is provided.
        /// </summary>
        [TestMethod]
        public void Action_Null_Throws()
        {
            var actionItem = ActionItemModels.GetValidActionItem();

            try
            {
                actionItem.Action = null;
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual(nameof(ActionItem.Action), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures <see cref="ActionItem.Action"/> throws if white-space is provided.
        /// </summary>
        [TestMethod]
        public void Action_WhiteSpace_Throws()
        {
            var actionItem = ActionItemModels.GetValidActionItem();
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
                    Assert.AreEqual(nameof(ActionItem.Action), exception.ParamName);
                }
            }
        }

        /// <summary>
        /// Ensures that <see cref="ActionItem.Action"/> trims any trailing white space.
        /// </summary>
        [TestMethod]
        public void Action_TrailingWhiteSpace_Trims()
        {
            const string expectedValue = "Test Action";
            var actionItem = ActionItemModels.GetValidActionItem();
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
        /// Ensures that <see cref="ActionItem.Action"/> stores if a valid value is provided.
        /// </summary>
        [TestMethod]
        public void Action_Valid_Stores()
        {
            const string expectedValue = "Test Action";
            var actionItem = ActionItemModels.GetValidActionItem();

            actionItem.Action = expectedValue;

            Assert.AreEqual(expectedValue, actionItem.Action);
        }

        /// <summary>
        /// Ensures that <see cref="ActionItem.Deadline"/> throws if a default date is provided.
        /// </summary>
        [TestMethod]
        public void Deadline_Default_Throws()
        {
            var actionItem = ActionItemModels.GetValidActionItem();

            try
            {
                actionItem.Deadline = default(DateTimeOffset);
                Assert.Fail($"{nameof(ArgumentException)} not thrown.");
            }
            catch (ArgumentException exception)
            {
                Assert.AreEqual(nameof(ActionItem.Deadline), exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that <see cref="ActionItem.Deadline"/> stores if a valid date is provided.
        /// </summary>
        [TestMethod]
        public void Deadline_Valid_Stores()
        {
            var actionItem = ActionItemModels.GetValidActionItem();
            var expectedDateTime = new DateTimeOffset(2016, 07, 27, 14, 15, 0, TimeSpan.Zero);

            actionItem.Deadline = expectedDateTime;

            Assert.AreEqual(expectedDateTime, actionItem.Deadline);
        }

        /// <summary>
        /// Ensures that <see cref="ActionItem.SilentProcedure"/> defaults to false for a new item.
        /// </summary>
        [TestMethod]
        public void SilentProcedure_NewActionItem_False()
        {
            var actionItem = ActionItemModels.GetValidActionItem();

            Assert.IsFalse(actionItem.SilentProcedure);
        }

        /// <summary>
        /// Ensures that <see cref="ActionItem.SilentProcedure"/> stores if a valid value is provided.
        /// </summary>
        [TestMethod]
        public void SilentProcedure_Valid_Stores()
        {
            var actionItem = ActionItemModels.GetValidActionItem();

            actionItem.SilentProcedure = true;

            Assert.IsTrue(actionItem.SilentProcedure);
        }

        /// <summary>
        /// Ensures that <see cref="ActionItem.Status"/> defaults to <see cref="ActionItemStatus.Closed"/> for a new
        /// item.
        /// </summary>
        [TestMethod]
        public void Status_NewActionItem_Open()
        {
            var actionItem = ActionItemModels.GetValidActionItem();

            Assert.AreEqual(ActionItemStatus.Open, actionItem.Status);
        }

        /// <summary>
        /// Ensures that <see cref="ActionItem.Status"/> stores if a valid value is provided.
        /// </summary>
        [TestMethod]
        public void Status_Valid_Stores()
        {
            const ActionItemStatus expectedStatus = ActionItemStatus.Closed;
            var actionItem = ActionItemModels.GetValidActionItem();

            actionItem.Status = expectedStatus;

            Assert.AreEqual(expectedStatus, actionItem.Status);
        }

        [TestMethod]
        public void IncludedActionees_IncludedAndExemeptActionees_OnlyIncluded()
        {
            // Create the action item that will be used in the test.
            var actionItem = ActionItemModels.GetValidActionItem();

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

            // Convert above lists of DocumentOwner to ActionItemActionees.
            var actionItemActionees = new List<ActionItemActionees>();
            actionItemActionees.AddRange(expectedIncludedActionees.Select(actionee =>
                new ActionItemActionees(actionItem, actionee, ActioneeInclusionType.Included)));
            actionItemActionees.AddRange(exemptActionees.Select(actionee =>
                new ActionItemActionees(actionItem, actionee, ActioneeInclusionType.Exempt)));

            // Assign all the actionees to the action item.
            actionItem.Actionees = actionItemActionees;

            // Call the property to get the actionees.
            var includedActionees = actionItem.IncludedActionees;

            // Assert only the included actionees are returned.
            CollectionAssert.AreEqual(expectedIncludedActionees, includedActionees.ToList());
        }

        [TestMethod]
        public void ExemptActionees_IncludedAndExemptActionees_OnlyExempt()
        {
            // Create the action item that will be used in the test.
            var actionItem = ActionItemModels.GetValidActionItem();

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

            // Convert above lists of DocumentOwner to ActionItemActionees.
            var actionItemActionees = new List<ActionItemActionees>();
            actionItemActionees.AddRange(expectedExemptActionees.Select(actionee =>
                new ActionItemActionees(actionItem, actionee, ActioneeInclusionType.Exempt)));
            actionItemActionees.AddRange(includedActionees.Select(actionee =>
                new ActionItemActionees(actionItem, actionee, ActioneeInclusionType.Included)));

            // Assign all the actionees to the action item.
            actionItem.Actionees = actionItemActionees;

            // Call the property to get the actionees.
            var exemptActionees = actionItem.ExemptActionees;

            // Assert only the included actionees are returned.
            CollectionAssert.AreEqual(expectedExemptActionees, exemptActionees.ToList());
        }
    }
}
