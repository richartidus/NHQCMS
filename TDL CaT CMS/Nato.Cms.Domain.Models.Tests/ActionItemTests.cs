using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="ActionItem"/> domain model.
    /// </summary>
    [TestClass]
    public class ActionItemTests
    {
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
    }
}
